using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client;
using Sotels.SmartCollect.PaymentService.Consts;
using Sotels.SmartCollect.PaymentService.Db;
using Sotels.SmartCollect.PaymentService.Interfaces;
using Sotels.SmartCollect.PaymentService.Models;
using Sotels.SmartCollect.PaymentService.Models.Dashboard;
using Sotels.SmartCollect.PaymentService.Models.RabbitMq;
using Sotels.SmartCollect.PaymentService.Utilities;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Sotels.SmartCollect.PaymentService.Services
{
    public class PaymentService : ITransaction
    {
        private readonly sc_paymentContext _context;
        RabbitMqConfiguration _rabbitMqConfiguration;
        private readonly ICollects _icollects;
        private readonly ICollectors _icollectors;
        private readonly Imember _imember;
        public PaymentService(sc_paymentContext context, ICollects icollects, ICollectors collectors, IOptions<RabbitMqConfiguration> rabbitMqOptions, Imember imember)
        {
            _icollects = icollects;
            _context = context;
            _icollectors = collectors;
            _rabbitMqConfiguration = rabbitMqOptions.Value;
            _imember = imember;
        }

        #region Changer le statut des transactions "en cours" en fonction de la durée 

        public async Task<StandardResult> ChangeTransactionStatut(List<Db.Transaction> transactions)
        {
            try
            {
                List<string> transactionIdstring = transactions.Select(e => e.TransactionId.ToString()).ToList();

                var trans = await _context.Transaction.Where(e => transactionIdstring.Contains(e.TransactionId.ToString())).ToListAsync();
                if (trans.Any())
                {
                    //** Changer les statuts "En cours" en "Echoué"
                    trans.ForEach(e =>
                    {
                        e.TransactionStatusCode = Consts.TransactionStatus.CodeTransactionFailed;
                    });
                    await _context.SaveChangesAsync();
                    return new StandardResult { IsSuccess = true, Message = "Update success!! " };
                }
                return new StandardResult { IsSuccess = false, Message = "Ces transactions n'existent pas. " };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResult { IsSuccess = false, Message = "Erreur survenue." };
            }
        }


        public async Task<List<Db.Transaction>> GetTransactionPendingByDelai()
        {
            try
            {

                var trans = await _context.Transaction.Where(e =>
                     e.TransactionStatusCode == Consts.TransactionStatus.CodeTransactionIsPending
                    && (DateTime.UtcNow - e.Transactiondate).TotalMinutes >= 50
                    ).ToListAsync();

                return trans;
            }
            catch (System.Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return null;
            }
        }

        #endregion
        public async Task<StandardResult> TeleversTransactions(List<Models.TransactionModel> transactions)
        {
            try
            {

                var b = await EnqueueTeleversement(transactions);
                if (!b)
                {
                    return new StandardResult { IsSuccess = false, Message = "Erreur survenue." };
                }

                return new StandardResult { IsSuccess = false, Message = "Traitement en cours." };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResult { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        public async Task<bool> EnqueueTeleversement(List<Models.TransactionModel> transaction)
        {

            try
            {
                var factory = new ConnectionFactory() { HostName = _rabbitMqConfiguration.Hostname, Port = _rabbitMqConfiguration.Port, UserName = _rabbitMqConfiguration.UserName, Password = _rabbitMqConfiguration.Password };

                using (var connection = factory.CreateConnection())
                using (var channel = connection.CreateModel())
                {
                    channel.QueueDeclare(queue: Queues.televersTransactions, durable: false, exclusive: false, autoDelete: false, arguments: null);
                    var json = JsonConvert.SerializeObject(transaction);
                    var body = System.Text.Encoding.UTF8.GetBytes(json);
                    channel.BasicPublish(exchange: "", routingKey: Queues.televersTransactions, basicProperties: null, body: body);
                }

                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return false;

            }
        }

        public async Task<ResultMobileTransaction> MobileTransaction(TransactionModel transaction)
        {
            try
            {
                // Récupération du collecteur par défaut
                var collector = await _icollectors.GetCollectorByCode(CollectorDefayultCode.CollectorCode);
                if (collector == null || !collector.Isactive)
                {
                    return new ResultMobileTransaction
                    {
                        IsSuccess = false,
                        Message = collector == null
                            ? "Ce collecteur n'est pas enregistré."
                            : "Le collecteur est désactivé."
                    };
                }

                // Récupération du membre
                var member = await _imember.GetMemberByLogin(transaction.Login);
                if (member == null)
                {
                    return new ResultMobileTransaction
                    {
                        IsSuccess = false,
                        Message = "Le membre n'est pas enregistré."
                    };
                }

                // Recherche du cycle de collecte
                var searchParams = new SearchModel
                {
                    ActivityId = transaction.ActivityId ?? Guid.Empty,
                    Memberid = member.Memberid
                };

                var collectCycle = await _imember.SingleCollectcycleByActivityMember(searchParams);

                // Si aucun cycle trouvé, en créer un
                if (collectCycle == null)
                {
                    var cycleMembers = new List<Models.CollectCycleMember>
            {
                new()
                {
                    ActivityId = transaction.ActivityId ?? Guid.Empty,
                    Memberid = member.Memberid,
                    Name = string.Empty,
                    IsTontine = false,
                    Stake = 100,
                    Negociatedcomission = 0,
                    Cycledaycount = 1,
                    Isclosed = false
                }
            };

                    var result = await _imember.CreateCycleMemberMulti(cycleMembers);
                    if (!result.IsSuccess)
                    {
                        return new ResultMobileTransaction
                        {
                            IsSuccess = false,
                            Message = $"Erreur lors de la création du cycle : {result.Message}"
                        };
                    }

                    // Récupérer à nouveau le cycle après la création
                    collectCycle = await _imember.SingleCollectcycleByActivityMember(searchParams);
                }

                if (collectCycle == null)
                {
                    return new ResultMobileTransaction
                    {
                        IsSuccess = false,
                        Message = "Impossible de récupérer le cycle après création."
                    };
                }

                // Génération de l'ID de collecte
                transaction.Collectid = Guid.NewGuid();
                transaction.Collectcycleid = collectCycle.Collectcycleid;
                transaction.Collectorid = collector.Collectorid;
                transaction.Memberid = member.Memberid;

                return new ResultMobileTransaction
                {
                    Transaction = transaction,
                    IsSuccess = true,
                    Message = "OK"
                };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error($"Erreur dans MobileTransaction : {ex}");
                return new ResultMobileTransaction
                {
                    IsSuccess = false,
                    Message = "Une erreur est survenue lors du traitement de la transaction."
                };
            }
        }



        public async Task<StandardResult> PostTransaction(TransactionModel transaction)
        {
            try
            {

                if (transaction.ChannelCode == Channel.Mobile)
                {
                    var mbresult = await MobileTransaction(transaction);
                    if (mbresult.IsSuccess)
                    {
                        var resultMobileMoney = await MobileMoneyTransaction(transaction);
                        return resultMobileMoney;
                    }

                    return new StandardResult { IsSuccess = false, Message = mbresult.Message };
                }
                else
                {

                    var collector = await _icollectors.GetOneCollector(transaction.Collectorid);

                    if (collector == null) { return new StandardResult { IsSuccess = false, Message = "Ce collecteur n'est pas enregistré." }; }
                    if (!collector.Isactive) { return new StandardResult { IsSuccess = false, Message = "Collecteur est désactivé." }; }


                    Guid collectid = Guid.NewGuid();

                    transaction.Collectid = collectid;

                    switch (transaction.TransactiontypeCode)
                    {
                        case TransactionTypeCode.MobileMoney:   // transaction mobile money  = where transaction type code ==  01
                            var resultMobileMoney = await MobileMoneyTransaction(transaction);
                            return resultMobileMoney;

                        case TransactionTypeCode.Cash: // transaction cash = where transaction type code ==  02

                            var md = new Collect
                            {
                                Syncedby = transaction.Syncedby,
                                Collectorid = (Guid)transaction.Collectorid,
                                Cycledaycount = transaction.Cycledaycount,
                                Collectcycleid = (Guid)transaction.Collectcycleid,
                                Collectid = collectid,
                                Memberid = (Guid)transaction.Memberid
                            };
                            var createcollect = await _icollects.CreateCollect(md);

                            if (createcollect.IsSuccess)
                            {


                                var resultCash = await CashTransaction(transaction);

                                if (resultCash.IsSuccess)
                                {
                                    var addcommission = await _icollectors.UpdateCommissionAmount(
                                        new Collector
                                        {
                                            Amount = transaction.Amount,
                                            Collectorid = (Guid)transaction.Collectorid,
                                            CommissioIsfix = transaction.CommissionIsFix
                                        });
                                    if (addcommission.IsSuccess)
                                    {
                                        await _context.SaveChangesAsync();
                                        return new StandardResult { TransactionReference = resultCash.TransactionReference, status = resultCash.status, IsSuccess = true, Message = "Effectué" };
                                    }
                                    return new StandardResult { IsSuccess = false, Message = addcommission.Message };
                                }


                                return new StandardResult { IsSuccess = false, Message = resultCash.Message };

                            }

                            return new StandardResult { IsSuccess = false, Message = createcollect.Message }; ;

                        default:
                            return new StandardResult { IsSuccess = false, Message = "Erreur survenue" };
                    }
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResult { IsSuccess = false, Message = "Erreur survenue" };
            }
        }

        // transaction par mobile money
        public async Task<Models.StandardResult> MobileMoneyTransaction(TransactionModel transaction)
        {
            try
            {
                var settingApi = await _context.SettingApiPayments.FirstOrDefaultAsync();
                if (settingApi == null) { return new StandardResult { IsSuccess = false, Message = "Erreur survenue." }; }
                // transaction 

                var transact = new Db.Transaction
                {
                    TransactionId = Guid.NewGuid(),
                    Transactiondate = DateTime.Now,
                    Amount = transaction.Amount,
                    EventDate = transaction.EventDate,
                    ReverseAmount = transaction.Amount - ((transaction.Amount * settingApi.ReversalRate) / 100),
                    TransactiontypeCode = transaction.TransactiontypeCode,
                    Checksum = $"{transaction.Amount}#{transaction.TransactionId}",
                    TransactionStatusCode = Consts.TransactionStatus.CodeTransactionIsPending,
                    Reference = string.Empty,
                    Method = TransactionTypeCode.MobileMoney,
                    Provider = transaction.Provider,
                    Msisdn = transaction.Msisdn,
                    Createby = "system",
                    Collectcycleid = (Guid)transaction.Collectcycleid,
                    TransactionSensCode = "01",
                    Collectid = (Guid)transaction.Collectid,
                    Collectorid = transaction.Collectorid,
                    Memberid = (Guid)transaction.Memberid,
                };
                transact.Checksum = ComputeSha256Hash(Convert.ToInt32(transact.Amount).ToString() + transact.TransactionId.ToString() + CollectSmart.Hsmv);
                _context.Transaction.Add(transact);


                var intentModel = new Models.RabbitMq.IntentModel
                {
                    amount = transact.Amount,// Convert.ToInt32(beneficiary.Amount),
                    msisdn = transact.Msisdn,
                    otp = transaction.Otp,
                    RatecomissionCollector = transaction.RatecomissionCollector,
                    AmountcomissionCollector = transaction.AmountcomissionCollector,
                    CommissionIsFix = transaction.CommissionIsFix,
                    name = transaction.Provider,
                    Action = Const.ActionPayment,
                    type = "mobile_money",
                    Cycledaycount = transaction.Cycledaycount,
                    CountryIsoCode = settingApi.CountryIsoCode,
                    Memberid = (Guid)transact.Memberid,
                    Collectorid = (Guid)transact.Collectorid,
                    Collectcycleid = (Guid)transaction.Collectcycleid,
                    xtenantKey = settingApi.ApiKey,
                    xmerchantKey = settingApi.MerchantId.ToString(),
                    reference = transact.TransactionId.ToString(),
                    TransactionId = transact.TransactionId
                };

                //enqueue de la transaction
                var b = await TenantUtility.EnqueueTransaction(intentModel, _rabbitMqConfiguration, Queues.payment);
                if (!b)
                {
                    transact.TransactionStatusCode = Consts.TransactionStatus.CodeTransactionFailed;
                    await _context.SaveChangesAsync();
                    return new StandardResult { TransactionReference = transact.TransactionId.ToString(), IsSuccess = false, Message = "Erreur survenue." };

                }

                await _context.SaveChangesAsync();
                return new StandardResult { TransactionReference = transact.TransactionId.ToString(), IsSuccess = true, Message = "Transaction initiée." };
            }
            catch (Exception e)
            {
                Serilog.Log.Error(e.ToString());
                return new StandardResult { IsSuccess = false, Message = "Erreur survenue" };
            }
        }
        // transaction cash
        public async Task<StandardResult> CashTransaction(TransactionModel transaction)
        {
            try
            {
                decimal commission = transaction.AmountcomissionCollector;

                if (!transaction.CommissionIsFix) //*** Si la commission du collecteur n'est pas fixe
                {

                    commission = (transaction.RatecomissionCollector * transaction.Amount) / 100;
                }

                var transact = new Db.Transaction
                {
                    TransactionId = Guid.NewGuid(),
                    Transactiondate = DateTime.Now,
                    EventDate = DateTime.Now,
                    Amount = transaction.Amount,
                    TransactiontypeCode = transaction.TransactiontypeCode,
                    Checksum = $"{transaction.Amount}#{transaction.TransactionId}",
                    TransactionStatusCode = Consts.TransactionStatus.CodeTransactionSuccess,
                    //Reference = await GenerateNumberReferenceAsync(DateTime.Now),                                
                    Reference = string.Empty,
                    Createby = "system",
                    CommissionAmount = commission,
                    Method = TransactionTypeCode.Cash,
                    Provider = "Espèce",
                    Msisdn = transaction.Msisdn,
                    TransactionSensCode = "01",
                    Collectid = (Guid)transaction.Collectid,
                    Collectorid = transaction.Collectorid,
                    Collectcycleid = (Guid)transaction.Collectcycleid,
                    Memberid = (Guid)transaction.Memberid,
                };


                transact.Checksum = ComputeSha256Hash(Convert.ToInt32(transact.Amount).ToString() + transact.TransactionId.ToString() + CollectSmart.Hsmv);
                _context.Transaction.Add(transact);

                return new StandardResult { IsSuccess = true, Message = "Transaction effectuée", TransactionReference = transact.TransactionId.ToString() };


            }
            catch (Exception e)
            {
                Serilog.Log.Error(e.ToString());
                return new StandardResult { IsSuccess = false, Message = "Erreur survenue" };
            }
        }

        public async Task<string> GenerateNumberReferenceAsync(DateTime date)
        {
            var referenceCreated = Models.Utilities.CreateReference(10);
            var minutes = date.Minute;
            var hour = date.Hour;
            var reference = minutes.ToString() + hour.ToString() + referenceCreated;
            var verifRefticket = await _context.Transaction.FirstOrDefaultAsync(b => b.Reference == reference);
            while (verifRefticket != null)
            {
                var referenceReCreated = Models.Utilities.CreateReference(8);
                reference = minutes.ToString() + hour.ToString() + referenceReCreated;
                verifRefticket = await _context.Transaction.FirstOrDefaultAsync(b => b.Reference == reference);

            }
            return reference;

        }

        static string ComputeSha256Hash(string rawData)
        {
            // Create a SHA256
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Convert byte array to a string
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public async Task<TransactionModel> GetTransaction(string id)
        {
            try
            {
                var tran = await _context.Transaction.Select(e => new Models.TransactionModel
                {
                    Amount = e.Amount,
                    Provider = e.Provider,
                    Memberid = e.Memberid,
                    Collectid = e.Collectid,
                    EventDate = e.EventDate,
                    Collectorid = (Guid)e.Collectorid,
                    Method = e.Method,
                    TransactionId = e.TransactionId,
                    Transactiondate = e.Transactiondate,
                    TransactionSensCode = e.TransactionSensCode,
                    TransactionStatusCode = e.TransactionStatusCode,
                    TransactiontypeCode = e.TransactiontypeCode,
                    Msisdn = e.Msisdn,
                    Checksum = e.Checksum
                }).FirstOrDefaultAsync(e => e.TransactionId == Guid.Parse(id));

                return tran;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return null;
            }
        }

        public async Task<List<TransactionSearchMd>> MemberTransactions(SearchModel searchModel)
        {
            try
            {
                // Définition des dates avec des valeurs par défaut
                var startDate = searchModel.StartDate == default
                    ? DateTime.Now.Date.AddDays(-1)
                    : searchModel.StartDate.Date;

                var endDate = (searchModel.EndDate == default
                    ? DateTime.Now.Date
                    : searchModel.EndDate)
                    .Date.AddHours(23).AddMinutes(59);

                // Préparer la requête avec les filtres de base
                var query = _context.Transaction
                    .Where(e => e.Transactiondate >= startDate && e.Transactiondate <= endDate);

                // Si un login est spécifié, filtrer les transactions du membre
                if (!string.IsNullOrWhiteSpace(searchModel.Login))
                {
                    var member = (await _imember.GetLisMembers()).FirstOrDefault(e => e.Login == searchModel.Login);
                    if (member == null)
                    {
                        Serilog.Log.Warning($"Aucun membre trouvé avec le login : {searchModel.Login}");
                        return new List<TransactionSearchMd>();
                    }

                    query = query.Where(e => e.Memberid == member.Memberid);
                }

                // Exécuter la requête avec tri et projection
                var result = await query
                    .Include(e => e.TransactionStatusCodeNavigation) // Inclusion après le filtrage
                    .OrderByDescending(e => e.Transactiondate)
                    .Select(q => new TransactionSearchMd
                    {
                        Amount = q.Amount,
                        Transactiondate = q.Transactiondate,
                        Collectorid = q.Collectorid ?? Guid.Empty,
                        Method = q.Method,
                        Provider = q.Provider,
                        MemberName = searchModel.Login != null
                            ? searchModel.Login
                            : getMemberName(q.Memberid ?? Guid.Empty, new List<Member>()), // Éviter de charger tous les membres
                        TransactiondateString = q.Transactiondate.ToString("dd/MM/yyyy HH:mm"),
                        EventDate = q.EventDate,
                        Collectid = q.Collectid ?? Guid.Empty,
                        Memberid = q.Memberid ?? Guid.Empty,
                        TransactionStatusCode = q.TransactionStatusCode,
                        Status = GetTransactStatusString(q.TransactionStatusCode)
                    })
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Erreur lors de la récupération des transactions des membres.");
                return new List<TransactionSearchMd>();
            }
        }

        

        private static string GetTransactStatusString(string transStatus)
        {
            return transStatus switch
            {
                CodeTransaction.CodeTransactionSuccess => DemandeStatus.Effectuee,
                CodeTransaction.CodeTransactionIsPending => DemandeStatus.EnCours,
                CodeTransaction.CodeTransactionFailed => DemandeStatus.Echouee,
                CodeTransaction.CodeTransactionCanceled => DemandeStatus.Annule,
                _ => string.Empty
            };
        }

        public async Task<List<TransactionSearchMd>> SearchTransaction(SearchModel searchModel)
        {
            try
            {
                if (searchModel.StartDate == default)
                    searchModel.StartDate = DateTime.Now.Date.AddDays(-1);
                if (searchModel.EndDate == default)
                    searchModel.EndDate = DateTime.Now.Date;
                searchModel.StartDate = searchModel.StartDate.Date;
                searchModel.EndDate = searchModel.EndDate.Date.AddHours(23).AddMinutes(59);

                // Chargement en parallèle des collecteurs et membres pour améliorer les performances
                var collectorsTask = _icollectors.GetListCollectors();
                var membersTask = _imember.GetLisMembers();

                var query = _context.Transaction
                    .AsNoTracking() // Optimisation des performances
                    .Include(e => e.TransactionStatusCodeNavigation)
                    .Where(e => (e.ReversalId == null || e.ReversalId == Guid.Empty)
                                && e.Transactiondate >= searchModel.StartDate
                                && e.Transactiondate <= searchModel.EndDate);

                // Application des filtres conditionnels de manière fluide
                if (searchModel.Collectid != Guid.Empty)
                    query = query.Where(e => e.Collectid == searchModel.Collectid);

                if (searchModel.Memberid != Guid.Empty)
                    query = query.Where(e => e.Memberid == searchModel.Memberid);

                if (searchModel.Collectorid != Guid.Empty)
                    query = query.Where(e => e.Collectorid == searchModel.Collectorid);

                // Exécution des tâches en parallèle pour optimiser le chargement des données
                var transactions = await query.ToListAsync();
                var collectors = await collectorsTask;
                var members = await membersTask;

                // Création de la liste de résultats optimisée
                return transactions
                    .OrderByDescending(e => e.Transactiondate)
                    .Select(q => new TransactionSearchMd
                    {
                        Amount = q.Amount,
                        Transactiondate = q.Transactiondate,
                        Collectorid = q.Collectorid ?? Guid.Empty,
                        Method = q.Method,
                        Provider = q.Provider,
                        CollectorName = getCollectorName(q.Collectorid ?? Guid.Empty, collectors),
                        MemberName = getMemberName(q.Memberid ?? Guid.Empty, members),
                        TransactiondateString = q.Transactiondate.ToString("dd/MM/yyyy HH:mm"),
                        Collectid = q.Collectid ?? Guid.Empty,
                        Memberid = q.Memberid ?? Guid.Empty,
                        TransactionStatusCode = q.TransactionStatusCode,
                        Status = q.TransactionStatusCode switch
                        {
                            CodeTransaction.CodeTransactionSuccess => DemandeStatus.Effectuee,
                            CodeTransaction.CodeTransactionIsPending => DemandeStatus.EnCours,
                            CodeTransaction.CodeTransactionFailed => DemandeStatus.Echouee,
                            CodeTransaction.CodeTransactionCanceled => DemandeStatus.Annule,
                            _ => string.Empty
                        }
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Erreur lors de la recherche des transactions.");
                return new List<TransactionSearchMd>();
            }
        }


        public async Task<List<ReversalRequestMd>> SearchReversal(SearchModel searchModel)
        {
            try
            {

                if (searchModel.StartDate == default)
                    searchModel.StartDate = DateTime.Now.Date.AddDays(-1);
                if (searchModel.EndDate == default)
                    searchModel.EndDate = DateTime.Now.Date;
                searchModel.StartDate = searchModel.StartDate.Date;
                searchModel.EndDate = searchModel.EndDate.Date.AddHours(23).AddMinutes(59);


                // Récupérer tous les membres et activités
                var listMembers = await _imember.GetLisMembers();
                var listActivities = await _icollects.Getctivities();

                // Récupérer les demandes de reversement dans la plage de date
                var query = _context.ReversalRequest
                    .Where(e => e.CreateDate >= searchModel.StartDate && e.CreateDate <= searchModel.EndDate);

                if (searchModel.ActivityId != Guid.Empty)
                {
                    listActivities = listActivities.Where(e => e.ActivityId == searchModel.ActivityId).ToList();
                    query = query.Where(e => e.ActivityId == searchModel.ActivityId);
                }

                // Exécuter la requête et lister les résultats
                var p = await query.ToListAsync();

                var result = p.OrderByDescending(e => e.CreateDate).Select(q =>
                {
                    var member = listMembers.FirstOrDefault(m => m.Memberid == q.Memberid);
                    var activity = listActivities.FirstOrDefault(a => a.ActivityId == q.ActivityId);
                    return new ReversalRequestMd
                    {
                        ReversalId = q.ReversalId,
                        Approbator = q.Approbator,
                        Msisdn = q.Msisdn,
                        Description = q.Description,
                        CreateDate = q.CreateDate,
                        CreateDateString = q.CreateDate.ToString("dd/MM/yyyy HH:mm"),
                        ReversalStatus = q.ReversalStatus,
                        StatusLabel = GetReversalStatusString(q.ReversalStatus),
                        Amount = q.Amount,
                        MemberFullName = member != null ? $"{member.Contactpersonlastname} {member.Contactpersonfirstname}" : "Inconnu",
                        ActivityName = activity != null ? activity.Name : "Inconnu"

                    };

                }).ToList();


                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<ReversalRequestMd>();
            }
        }

        private static string GetReversalStatusString(string reversalStatus)
        {
            return reversalStatus switch
            {
                StatusReversal.Paye => DemandeStatus.Effectuee,
                StatusReversal.Attente => DemandeStatus.Enattente,
                StatusReversal.Rejet => DemandeStatus.Rejetee,
                StatusReversal.Echoue => DemandeStatus.Echouee,
                StatusReversal.Approved => DemandeStatus.Approved,
                StatusReversal.PayInitial => DemandeStatus.PayInitial,
                _ => string.Empty
            };
        }


        private string getCollectorName(Guid collectorid, List<Collector> collectors)
        {
            var c = collectors.FirstOrDefault(e => e.Collectorid.Equals(collectorid));
            if (c == null)
            {
                return "**";
            }
            return $"{c.Contactpersonlastname} {c.Contactpersonfirstname}";
        }

        private string getMemberName(Guid membid, List<Member> members)
        {
            var c = members.FirstOrDefault(e => e.Memberid.Equals(membid));
            if (c == null)
            {
                return "**";
            }
            return $"{c.Contactpersonlastname} {c.Contactpersonfirstname}";
        }


        public async Task<List<TransactByCollector>> TransactByCollectors()
        {
            try
            {
                var collectors = await _icollectors.GetListCollectors();
                var result = new List<TransactByCollector>();

                var query = await _context.Transaction
                    .Include(e => e.TransactionStatusCodeNavigation)
                    .Where(e => e.TransactionStatusCode == Consts.CodeTransaction.CodeTransactionSuccess).ToListAsync();

                foreach (var collector in collectors)
                {
                    var termsList = new List<int>();
                    var md = new TransactByCollector();

                    decimal totalamount = query.Where(e => e.Collectorid.Equals(collector.Collectorid)).Sum(e => e.Amount);
                    termsList.Add(Convert.ToInt32(totalamount));

                    md.name = $"{collector.Contactpersonlastname} {collector.Contactpersonfirstname}";
                    md.data = termsList;
                    result.Add(md);
                }
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<TransactByCollector>();
            }
        }

        public async Task<TransactByProvider> TransactByProvider()
        {
            try
            {
                var result = new TransactByProvider();
                var transact = await SearchTransactionSuccess();

                var query = transact.GroupBy(g => g.TransactType)
                                    .Select(g => new { key = g.Key, total = g.Sum(o => o.Amount) })
                                    .ToList();

                var termsList = new List<int>();
                var providerList = new List<string>();
                var colors = new List<string>();

                foreach (var item in query)
                {
                    termsList.Add(Convert.ToInt32(item.total));
                    providerList.Add(item.key);
                }
                result.AmountTotal = termsList;
                result.ProviderName = providerList;
                var color = MyColorManager.GetOrderedColors(providerList.Count());
                result.Colors = color.ToList();
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new TransactByProvider();
            }
        }

      
        public async Task<List<TransactionSearchMd>> SearchTransactionSuccess()
        {
            try
            {

                var collectors = await _icollectors.GetListCollectors();
                var members = await _imember.GetLisMembers();

                var query = await _context.Transaction
                    .Include(e => e.TransactionStatusCodeNavigation)
                    .Include(o => o.TransactiontypeCodeNavigation)
                    .Where(e => e.TransactionStatusCode == Consts.CodeTransaction.CodeTransactionSuccess)
                    .ToListAsync();

                var result = query.OrderByDescending(e => e.Transactiondate).Select(q => new TransactionSearchMd
                {
                    Amount = q.Amount,
                    Transactiondate = q.Transactiondate,
                    Collectorid = (Guid)q.Collectorid,
                    Method = q.Method,
                    Provider = q.Provider,
                    TransactType = q.TransactiontypeCodeNavigation.Name,
                    CollectorName = getCollectorName((Guid)q.Collectorid, collectors),
                    MemberName = getMemberName((Guid)q.Memberid, members),
                    TransactiondateString = q.Transactiondate.ToString("dd/MM/yyyy HH:mm"),
                    Collectid = (Guid)q.Collectid,
                    Memberid = (Guid)q.Memberid,
                    TransactionStatusCode = q.TransactionStatusCode,
                    Status = q.TransactionStatusCode switch
                    {
                        CodeTransaction.CodeTransactionSuccess => DemandeStatus.Effectuee,
                        CodeTransaction.CodeTransactionIsPending => DemandeStatus.EnCours,
                        CodeTransaction.CodeTransactionFailed => DemandeStatus.Echouee,
                        CodeTransaction.CodeTransactionCanceled => DemandeStatus.Annule,
                        _ => string.Empty
                    }

                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<TransactionSearchMd>();
            }
        }

        public async Task<decimal> GetTotalAmountSuccess()
        {
            try
            {
                var totalamount = await _context.Transaction
                    .Include(e => e.TransactionStatusCodeNavigation)
                    .Where(e => e.TransactionStatusCode == Consts.CodeTransaction.CodeTransactionSuccess)
                    .SumAsync(e => e.Amount);

                return totalamount;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return 0;
            }
        }


        public async Task<List<TransactByCollector>> CollectorTransByProvider(Guid collectorid)
        {
            try
            {
                // Liste des providers définie une seule fois
                var providers = new List<Provider>
                {
                    new() { Id = "01", Name = "orange" },
                    new() { Id = "02", Name = "mtn" },
                    new() { Id = "03", Name = "moov" },
                    new() { Id = "04", Name = "Espèce" }
                };

                // Récupérer les transactions filtrées directement dans la base de données
                var transactions = await _context.Transaction
                    .Where(e => e.TransactionStatusCode == Consts.CodeTransaction.CodeTransactionSuccess && e.Collectorid == collectorid)
                    .GroupBy(e => e.Provider)
                    .Select(g => new { Provider = g.Key, TotalAmount = g.Sum(e => e.Amount) })
                    .ToListAsync();

                // Initialiser le résultat avec les providers et le total des montants pour chaque provider
                var result = providers.Select(provider =>
                {
                    var totalAmount = transactions.FirstOrDefault(t => t.Provider == provider.Name)?.TotalAmount ?? 0;

                    return new TransactByCollector
                    {
                        name = provider.Name,
                        data = new List<int> { Convert.ToInt32(totalAmount) }
                    };
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<TransactByCollector>();
            }
        }

        public async Task<List<TransactByCollector>> CollectorTransByZones(Guid collectorid)
        {
            try
            {
                // Récupérer les zones associées au collector
                var zones = await _icollectors.GetCollectZoneList(collectorid);

                // Récupérer les membres associés à ces zones
                var members = await _imember.GetAllMemberOfZones(new MemberOfZones { Zones = zones });

                // Récupérer toutes les transactions réussies pour ce collector
                var transactions = await _context.Transaction
                    .Include(e => e.TransactionStatusCodeNavigation)
                    .Where(e => e.TransactionStatusCode == Consts.CodeTransaction.CodeTransactionSuccess && e.Collectorid == collectorid)
                    .ToListAsync();

                // Regrouper les transactions par Memberid pour éviter les répétitions
                var transactionsByMember = transactions
                    .GroupBy(t => t.Memberid)
                    .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));

                var result = new List<TransactByCollector>();

                foreach (var zone in zones)
                {
                    var md = new TransactByCollector
                    {
                        name = zone.Name,
                        ZoneName = new List<string> { zone.Name },
                        data = new List<int>()
                    };

                    // Récupérer les membres de la zone actuelle
                    var membersInZone = members.GetMembers.Where(m => m.Zonecode == zone.Zonecode).ToList();

                    decimal totalAmount = 0;

                    foreach (var member in membersInZone)
                    {
                        // Chercher la transaction pour chaque membre et ajouter son montant
                        if (transactionsByMember.TryGetValue(member.Memberid, out decimal memberAmount))
                        {
                            totalAmount += memberAmount;
                        }
                    }

                    // Ajouter le total des montants à la liste de données
                    md.data.Add(Convert.ToInt32(totalAmount));

                    // Ajouter la transaction agrégée pour cette zone à la liste des résultats
                    result.Add(md);
                }

                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<TransactByCollector>();
            }
        }



        public async Task<List<TransactByCollector>> GlobalTransByZone()
        {
            try
            {

                var result = new List<TransactByCollector>();
                var list = new List<Tuple<string, Guid, decimal, string>>();

                var zones = await _icollectors.CollectorsZoneList();
                var collectors = await _icollectors.GetListCollectors();
                List<string> collstring = zones.Select(col => col.Collectorid.ToString()).ToList();
                collectors = collectors.Where(e => collstring.Contains(e.Collectorid.ToString())).ToList();



                var transactions = await _context.Transaction
                    .Include(e => e.TransactionStatusCodeNavigation)
                    .Where(e => e.TransactionStatusCode == Consts.CodeTransaction.CodeTransactionSuccess).ToListAsync();

                foreach (var item in zones)
                {
                    var md = new TransactByCollector();
                    var termsList = new List<int>();
                    var typeList = new List<string>();

                    foreach (var collector in collectors)
                    {
                        if (item.Collectorid == collector.Collectorid)
                        {
                            decimal totalamount = transactions.Where(e => e.Collectorid.Equals(collector.Collectorid)).Sum(e => e.Amount);
                            termsList.Add(Convert.ToInt32(totalamount));
                            typeList.Add($"{collector.Contactpersonlastname} {collector.Contactpersonfirstname}");
                        }
                        md.data = termsList;
                        md.MemberName = typeList;
                        md.name = item.Name;
                        result.Add(md);
                    }


                }
                return result;


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<TransactByCollector>();
            }
        }

        public async Task<decimal> GetTotalAmountSuccessByCollector(Guid collectorid)
        {
            try
            {
                var totalamount = await _context.Transaction
                    .Include(e => e.TransactionStatusCodeNavigation)
                    .Where(e => e.TransactionStatusCode == Consts.CodeTransaction.CodeTransactionSuccess && e.Collectorid == collectorid)
                    .SumAsync(e => e.Amount);

                return totalamount;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return 0;
            }
        }

        public async Task<decimal> GetTotalAmountCommissionByCollector(Guid collectorid)
        {
            try
            {
                var totalamount = await _context.Transaction
                    .Include(e => e.TransactionStatusCodeNavigation)
                    .Where(e => e.TransactionStatusCode == Consts.CodeTransaction.CodeTransactionSuccess && e.Collectorid == collectorid)
                    .SumAsync(e => e.CommissionAmount);

                return totalamount;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return 0;
            }
        }

        public async Task<decimal> GetTotalAmountCommission()
        {
            try
            {
                var totalamount = await _context.Transaction
                    .Include(e => e.TransactionStatusCodeNavigation)
                    .Where(e => e.TransactionStatusCode == Consts.CodeTransaction.CodeTransactionSuccess)
                    .SumAsync(e => e.CommissionAmount);

                return totalamount;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return 0;
            }
        }
        public async Task<decimal> GetTotalAmountReversal()
        {
            try
            {
                var totalamount = await _context.Transaction
                    .Include(e => e.TransactionStatusCodeNavigation)
                    .Where(e => e.TransactionStatusCode == Consts.CodeTransaction.CodeTransactionSuccess)
                    .SumAsync(e => e.ReverseAmount);

                return totalamount;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return 0;
            }
        }

        public async Task<List<TransactionSearchMd>> GetTransactionByCollectcycle(Guid id)
        {
            try
            {

                var query = _context.Transaction
                    .Include(e => e.TransactionStatusCodeNavigation)
                    .Where(e => e.Collectcycleid == id);

                var p = await query.ToListAsync();
                var result = p.OrderByDescending(e => e.Transactiondate).Select(q => new TransactionSearchMd
                {
                    Amount = q.Amount,
                    Transactiondate = q.Transactiondate,
                    Collectorid = (Guid)q.Collectorid,
                    Method = q.Method,
                    Provider = q.Provider,
                    TransactiondateString = q.Transactiondate.ToString("dd/MM/yyyy HH:mm"),
                    Collectid = (Guid)q.Collectid,
                    Memberid = (Guid)q.Memberid,
                    TransactionStatusCode = q.TransactionStatusCode,
                    Status = q.TransactionStatusCode == CodeTransaction.CodeTransactionSuccess ? DemandeStatus.Effectuee : q.TransactionStatusCode == CodeTransaction.CodeTransactionIsPending ? DemandeStatus.EnCours : q.TransactionStatusCode == CodeTransaction.CodeTransactionFailed ? DemandeStatus.Echouee : q.TransactionStatusCode == CodeTransaction.CodeTransactionCanceled ? DemandeStatus.Annule : ""

                }).ToList();


                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<TransactionSearchMd>();
            }
        }

        public async Task<Activity> GetSingleActivity(Guid activityid)
        {
            try
            {
                var activity = await _icollects.GetSingleActivity(activityid);
                return activity;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error($"Erreur lors de la récupération de l'activité : {ex}");
                return new Activity(); // Retourne une liste vide au lieu de null
            }
        }

        public async Task<CollectResultModel> UpdateActivity(Activity activity)
        {
            try
            {
                var result = await _icollects.UpdateActivity(activity);
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error($"Erreur lors de la modification de l'activité : {ex}");
                return new CollectResultModel { IsSuccess = false, Message = "Erreur lors de la modification de l'activité" };
            }
        }

        public async Task<List<MemberPaymentSummaryDto>> GetActivityPayByMember(Guid activityId)
        {
            try
            {
                // Récupération de l'activité
                var activity = await _icollects.GetSingleActivity(activityId);
                if (activity == null)
                {
                    Serilog.Log.Error($"Activité avec ID {activityId} non trouvée.");
                    return new List<MemberPaymentSummaryDto>(); // Retourne une liste vide au lieu de null
                }

                // Récupération des membres de l'activité et leurs cycles
                var members = await _imember.GetCollectcycleMembers(activityId);
                var collectCycleIds = members
                    .SelectMany(m => m.Collectcycle)
                    .Select(c => c.Collectcycleid)
                    .ToList();

                if (!collectCycleIds.Any())
                {
                    Serilog.Log.Warning($"Aucun cycle de collecte trouvé pour l'activité ID {activityId}.");
                    return new List<MemberPaymentSummaryDto>();
                }

                // Récupération des transactions en base (évite AsEnumerable)
                var transactions = await _context.Transaction
                    .Where(t => t.TransactionStatusCode == Consts.TransactionStatus.CodeTransactionSuccess
                    && collectCycleIds.Contains((Guid)t.Collectcycleid))
                    .GroupBy(t => t.Memberid)
                    .Select(g => new
                    {
                        MemberId = g.Key,
                        TotalPaid = g.Sum(t => t.Amount),
                        PaymentCount = g.Count()
                    })
                    .ToListAsync();


                NumberFormatInfo nfi1 = new CultureInfo("fr-FR", false).NumberFormat;
                nfi1.NumberGroupSeparator = " ";

                // Construction du résultat
                var result = members.Select(m =>
                {
                    var payment = transactions.FirstOrDefault(p => p.MemberId == m.Memberid);
                    decimal totalToPay = activity.Amount * activity.PaymentCount;

                    return new MemberPaymentSummaryDto
                    {
                        MemberId = m.Memberid,
                        MemberName = $"{m.Contactpersonlastname} {m.Contactpersonfirstname}",
                        PaymentCount = payment?.PaymentCount ?? 0,
                        TotalPaid = payment?.TotalPaid ?? 0,
                        TotalToPay = totalToPay,
                        Status = (payment?.TotalPaid ?? 0) >= totalToPay ? "Terminé" : "En cours",
                        NbrePaiement = $"{Convert.ToInt64(payment?.PaymentCount ?? 0).ToString("N0", nfi1)} / {Convert.ToInt64(activity.PaymentCount).ToString("N0", nfi1)}",
                        PaiementTotal = $"{Convert.ToInt64(payment?.TotalPaid ?? 0).ToString("N0", nfi1)} / {Convert.ToInt64(totalToPay).ToString("N0", nfi1)}"

                    };
                }).ToList();

                // Vérifier si tous les membres ont le même nombre de paiements
                var distinctPaymentCounts = result.Select(r => r.PaymentCount).Distinct().ToList();
                bool allEqual = distinctPaymentCounts.Count == 1;

                Serilog.Log.Information($"Tous les membres ont le même nombre de paiements : {allEqual}");

                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error($"Erreur lors de la récupération des paiements de l'activité {activityId} : {ex}");
                return new List<MemberPaymentSummaryDto>(); // Retourne une liste vide au lieu de null
            }
        }

        // Récupérer la liste des membres qui n'ont pas été reversés
        public async Task<List<Member>> GetMembersWithoutReversal(Guid activityId)
        {
            try
            {
                // Récupérer la liste des membres liés à l'activité
                var members = await _imember.GetActivityMembers(activityId);

                // Récupérer la liste des reversements pour cette activité
                var reversals = await _context.ReversalRequest.Where(e => e.Reversed == true && e.ActivityId == activityId).ToListAsync();

                // Filtrer les membres qui n'ont pas de reversement
                var membersWithoutReversal = members
                    .Where(m => !reversals.Any(r => r.Memberid == m.Memberid))
                    .Select(e => new Member { Memberid = e.Memberid, Name = $"{e.Contactpersonlastname} {e.Contactpersonfirstname}" })
                    .ToList();

                return membersWithoutReversal;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error($"Erreur lors de la récupération des membres sans reversement: {ex}");
                return new List<Member>();
            }
        }

        // Nombre de reversements effectués
        public async Task<int> GetReversalNumber(Guid activityId)
        {
            int reversedCount = await _context.ReversalRequest.Where(r => r.ActivityId == activityId).CountAsync();
            // Numéro de reversement en cours
            return reversedCount + 1;
        }

        public async Task<bool> IsLastReversalCompleted(Guid activityId)
        {
            var lastReversal = await _context.ReversalRequest
                .Where(r => r.ActivityId == activityId)
                .OrderByDescending(r => r.ReversalId)
                .FirstOrDefaultAsync();

            return lastReversal == null || lastReversal.ReversalStatus == StatusReversal.Paye;
        }

        public async Task<List<Models.ReversalRequestMd>> GetListReversal()
        {
            try
            {
                NumberFormatInfo nfi = new CultureInfo("en-US", false).NumberFormat; nfi.NumberGroupSeparator = " ";

                var reversals = await _context.ReversalRequest.Select(reversalRequestMd =>
                                                                    new Models.ReversalRequestMd
                                                                    {
                                                                        ActivityId = reversalRequestMd.ActivityId,
                                                                        Amount = reversalRequestMd.Amount,
                                                                        Approbator = reversalRequestMd.Approbator,
                                                                        Createby = reversalRequestMd.Createby,
                                                                        CreateDate = reversalRequestMd.CreateDate,
                                                                        IsMobileMoney = reversalRequestMd.IsMobileMoney,
                                                                        Memberid = reversalRequestMd.Memberid,
                                                                        Msisdn = reversalRequestMd.Msisdn,
                                                                        ReversalId = reversalRequestMd.ReversalId,
                                                                        ReversalMethod = reversalRequestMd.ReversalMethod,
                                                                        ReversalStatus = reversalRequestMd.ReversalStatus,
                                                                        Approvaldate = reversalRequestMd.Approvaldate,
                                                                        Reversed = reversalRequestMd.Reversed,
                                                                        Updateby = reversalRequestMd.Updateby

                                                                    }).ToListAsync();

                return reversals;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new List<Models.ReversalRequestMd>();
            }
        }



        public async Task<StandardResult> CreateReverslRequest(CreateReversalRequestMd reversalRequestMd)
        {
            try
            {
                // ReversalRequest
                var reversal = new Db.ReversalRequest
                {
                    ActivityId = reversalRequestMd.ActivityId,
                    Amount = reversalRequestMd.Amount,
                    Approbator = "system",
                    Createby = reversalRequestMd.Createby,
                    CreateDate = reversalRequestMd.CreateDate,
                    IsMobileMoney = true,
                    Memberid = reversalRequestMd.Memberid,
                    Msisdn = reversalRequestMd.Msisdn,
                    ReversalId = reversalRequestMd.ReversalId,
                    ReversalMethod = 0,
                    ReversalStatus = reversalRequestMd.ReversalStatus

                };
                reversal.Checksum = ComputeSha256Hash(Convert.ToInt32(reversal.Amount).ToString() + reversal.ReversalId.ToString() + CollectSmart.Hsmv);

                // transaction 

                var transact = new Db.Transaction
                {
                    TransactionId = Guid.NewGuid(),
                    Transactiondate = DateTime.Now,
                    Amount = reversalRequestMd.Amount,
                    ReverseAmount = 0,
                    Memberid = reversalRequestMd.Memberid,
                    Collectcycleid = Guid.Empty,
                    Collectid = Guid.Empty,
                    Collectorid = Guid.Empty,
                    TransactiontypeCode = TransactionTypeCode.MobileMoney,
                    TransactionStatusCode = Consts.TransactionStatus.CodeTransactionIsPending,
                    Reference = string.Empty,
                    Method = TransactionTypeCode.MobileMoney,
                    Provider = reversalRequestMd.Provider,
                    ReversalId = reversal.ReversalId,
                    Msisdn = reversalRequestMd.Msisdn,
                    Createby = "system",
                    TransactionSensCode = "01"
                };
                transact.Checksum = ComputeSha256Hash(Convert.ToInt32(transact.Amount).ToString() + transact.TransactionId.ToString() + CollectSmart.Hsmv);

                _context.ReversalRequest.Add(reversal);
                _context.Transaction.Add(transact);
                await _context.SaveChangesAsync();
                return new StandardResult { TransactionReference = transact.TransactionId.ToString(), IsSuccess = true, Message = "Reversement initié." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResult { IsSuccess = false, Message = "Erreur survenue" };
            }
        }
        public async Task<StandardResult> UpdateReverslRequest(ReversalEditMd reversalRequestMd)
        {
            try
            {

                var reversalRequest = await _context.ReversalRequest.Where(e => e.ReversalId == reversalRequestMd.ReversalId).FirstOrDefaultAsync();

                if (reversalRequest == null)
                {
                    return new StandardResult { IsSuccess = false, Message = "Reversal not found" };
                }

                var transact = await _context.Transaction.Where(e => e.ReversalId == reversalRequestMd.ReversalId).FirstOrDefaultAsync();
                if (transact == null)
                {
                    return new StandardResult { IsSuccess = false, Message = "Transaction not found" };
                }
                // ReversalRequest

                reversalRequest.Amount = reversalRequestMd.Amount;
                reversalRequest.Approbator = "system";
                reversalRequest.Memberid = reversalRequestMd.Memberid;
                reversalRequest.Msisdn = reversalRequestMd.Msisdn;
                reversalRequest.ReversalStatus = StatusReversal.Attente;
                reversalRequest.Description = string.Empty;
                // Transaction
                transact.Provider = reversalRequestMd.Provider;
                transact.Msisdn = reversalRequestMd.Msisdn;

                await _context.SaveChangesAsync();
                return new StandardResult { IsSuccess = true, Message = "Reversement modifié." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResult { IsSuccess = false, Message = "Erreur survenue" };
            }
        }

        public async Task<StandardResult> PayerAdherent(ReversalEditMd reversalRequestMd)
        {
            try
            {
                var settingApi = await _context.SettingApiPayments.FirstOrDefaultAsync();
                if (settingApi == null) { return new StandardResult { IsSuccess = false, Message = "Erreur sur la configuration de GateWay." }; }
                var reverfound = await _context.ReversalRequest.FindAsync(reversalRequestMd.ReversalId);
                if (reverfound == null)
                { return new StandardResult { IsSuccess = false, Message = "Reversement n'existe pas" }; }
                if (reverfound.ReversalStatus != StatusReversal.Approved) { return new StandardResult { IsSuccess = false, Message = "Demande non approuvée." }; }
                reverfound.PaidBy = reversalRequestMd.Updateby;
                reverfound.PaymentDate = DateTime.Now;
                reverfound.ReversalStatus = StatusReversal.PayInitial;


                var transaction = await _context.Transaction.Where(e => e.ReversalId.Equals(reversalRequestMd.ReversalId)).FirstOrDefaultAsync();
                if (transaction == null) { return new StandardResult { IsSuccess = false, Message = "La transaction n'existe pas." }; }

                var intentModel = new Models.RabbitMq.IntentModel
                {
                    amount = transaction.Amount,
                    msisdn = $"{settingApi.CountryCode}{transaction.Msisdn}",
                    otp = string.Empty,
                    Action = Const.ActionTransfert,
                    RatecomissionCollector = 0,
                    AmountcomissionCollector = 0,
                    CommissionIsFix = false,
                    name = transaction.Provider,
                    type = "mobile_money",
                    Cycledaycount = 0,
                    CountryIsoCode = settingApi.CountryIsoCode,
                    xtenantKey = settingApi.ApiKey,
                    xmerchantKey = settingApi.MerchantId.ToString(),
                    reference = transaction.TransactionId.ToString(),
                    TransactionId = transaction.TransactionId
                };

                // enqueue de la transaction
                var b = await TenantUtility.EnqueueTransaction(intentModel, _rabbitMqConfiguration, Queues.payment);
                if (!b)
                {
                    Serilog.Log.Error("Impossible d'envoyer les données à la queue.");
                    return new StandardResult { TransactionReference = transaction.TransactionId.ToString(), IsSuccess = false, Message = "Erreur survenue." };

                }

                await _context.SaveChangesAsync();
                return new StandardResult { IsSuccess = true, Message = "Paiement initié." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResult { IsSuccess = false, Message = "Erreur survenue" };
            }
        }

        public async Task<StandardResult> RejectReversal(RejetReversalMd reversalRequestMd)
        {
            try
            {
                var reverfound = await _context.ReversalRequest.FindAsync(reversalRequestMd.ReversalId);
                if (reverfound == null)
                {
                    return new StandardResult { IsSuccess = false, Message = "Reversement n'existe pas" };
                }

                if (reverfound.ReversalStatus != StatusReversal.Attente)
                {
                    return new StandardResult { IsSuccess = false, Message = "Demande déjà traitée." };
                }
                reverfound.ReversalStatus = StatusReversal.Rejet;
                reverfound.Updateby = reversalRequestMd.Updateby;
                reverfound.UpdateDate = DateTime.Now;
                reverfound.Description = reversalRequestMd.Description;

                await _context.SaveChangesAsync();
                return new StandardResult { IsSuccess = true, Message = "Demande rejetée." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResult { IsSuccess = false, Message = "Erreur survenue" };
            }
        }

        public async Task<StandardResult> ConfirmeReversal(RejetReversalMd reversalRequestMd)
        {
            try
            {

                var reverfound = await _context.ReversalRequest.FindAsync(reversalRequestMd.ReversalId);
                if (reverfound == null)
                {
                    return new StandardResult { IsSuccess = false, Message = "Reversement n'existe pas" };
                }

                if (reverfound.ReversalStatus != StatusReversal.Attente)
                {
                    return new StandardResult { IsSuccess = false, Message = "Demande déjà traitée." };
                }
                reverfound.ReversalStatus = StatusReversal.Approved;
                reverfound.Approvaldate = DateTime.Now;
                reverfound.Approbator = reversalRequestMd.Updateby;
                await _context.SaveChangesAsync();
                return new StandardResult { IsSuccess = true, Message = "Demande approuvée." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResult { IsSuccess = false, Message = "Erreur survenue" };
            }
        }

        public async Task<Models.ReversalRequestMd> GetSingleReversal(Guid id)
        {
            try
            {
                var listMembers = await _imember.GetLisMembers();

                // Récupération du ReversalRequest en premier
                var reversalRequest = await _context.ReversalRequest.Where(e => e.ReversalId == id).FirstOrDefaultAsync();
                if (reversalRequest == null)
                    return null; // Retourne null si aucun reversement trouvé
                                 // Trouver le membre correspondant
                var member = listMembers.FirstOrDefault(m => m.Memberid == reversalRequest.Memberid);
                var transaction = await _context.Transaction.FirstOrDefaultAsync(e => e.ReversalId == id);
                // Construire l'objet de retour
                var reversal = new Models.ReversalRequestMd
                {
                    ActivityId = reversalRequest.ActivityId,
                    Amount = reversalRequest.Amount,
                    Approbator = "system",
                    Provider = transaction.Provider,
                    Createby = reversalRequest.Createby,
                    CreateDate = reversalRequest.CreateDate,
                    IsMobileMoney = reversalRequest.IsMobileMoney,
                    Memberid = reversalRequest.Memberid,
                    Msisdn = reversalRequest.Msisdn,
                    ReversalId = reversalRequest.ReversalId,
                    ReversalMethod = reversalRequest.ReversalMethod,
                    ReversalStatus = reversalRequest.ReversalStatus,
                    MemberFullName = member != null ? $"{member.Contactpersonlastname} {member.Contactpersonfirstname}" : "Inconnu",
                };

                return reversal;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return null;
            }
        }
    }
}
