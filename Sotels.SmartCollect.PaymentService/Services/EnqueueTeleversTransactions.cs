
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Sotels.SmartCollect.PaymentService.Consts;
using Sotels.SmartCollect.PaymentService.Db;
using Sotels.SmartCollect.PaymentService.Interfaces;
using Sotels.SmartCollect.PaymentService.Models;
using Sotels.SmartCollect.PaymentService.Models.RabbitMq;
using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using static System.Formats.Asn1.AsnWriter;

namespace Sotels.SmartCollect.PaymentService.Services
{
    public class EnqueueTeleversTransactions : IHostedService
    {
    
        private RabbitMQ.Client.IModel channel;
        private IConnection connection;
        private readonly string hostname;
        private readonly int port;
        private readonly ICollects _icollects;
        private readonly ICollectors _icollectors;
        private readonly string username;
        private readonly string password;
        private readonly IServiceProvider serviceProvider;
     

        public EnqueueTeleversTransactions(IOptions<RabbitMqConfiguration> rabbitMqOptions, ICollects icollects, ICollectors collectors, IServiceProvider serviceProvider)
        {

            hostname = rabbitMqOptions.Value.Hostname;
            port = rabbitMqOptions.Value.Port;
            _icollects = icollects;
            _icollectors = collectors;
            username = rabbitMqOptions.Value.UserName;
            password = rabbitMqOptions.Value.Password;
            this.serviceProvider = serviceProvider;
            InitializeRabbitMqListener();
        }

        private void InitializeRabbitMqListener()
        {
            var factory = new ConnectionFactory
            {
                HostName = hostname,
                Port = port,
                UserName = username,
                Password = password,

            };
            connection = factory.CreateConnection();
            connection.ConnectionShutdown += Connection_ConnectionShutdown;
            channel = connection.CreateModel();
            channel.QueueDeclare(queue: Queues.televersTransactions, durable: false, exclusive: false, autoDelete: false, arguments: null);
        }
        private void Connection_ConnectionShutdown(object sender, ShutdownEventArgs e)
        {
            Serilog.Log.Error("Connection Shut Down TransactionsServices");
        }
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                var consumer = new EventingBasicConsumer(channel);
                consumer.Received += async (model, ea) =>
                {
                    using (var scope = serviceProvider.CreateScope())
                    {
                        var body = ea.Body;
                    var message = Encoding.UTF8.GetString(body.ToArray());
                    var transactReceived = JsonConvert.DeserializeObject<List<Models.TransactionModel>>(message);

                    var dbcontext = scope.ServiceProvider.GetService<sc_paymentContext>();

                        var collectresult = await CreateMultiplCollect(transactReceived);

                        if (collectresult.IsSuccess)
                        {
                           var commissupdate = await UpdateCommissionMultipl(transactReceived);
                            if (commissupdate.IsSuccess)
                            {
                                await SaveTransactions(transactReceived, dbcontext);
                            }
                        }


                };
                };
                channel.BasicConsume(queue: Queues.televersTransactions, autoAck: true, consumer: consumer);

                await Task.CompletedTask;

            }

            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);

            }
        }


        private async Task<StandardResult> SaveTransactions(List<Models.TransactionModel> transactions, sc_paymentContext context)
        {
            try
            {
                var settingApi = await context.SettingApiPayments.FirstOrDefaultAsync();

                var transact = transactions.Select(q => new Db.Transaction
                {
                    TransactionId = Guid.NewGuid(),
                    Transactiondate = DateTime.Now,
                    Amount = q.Amount,
                    ReverseAmount = q.Amount - ((q.Amount * settingApi.ReversalRate) / 100),
                    TransactiontypeCode = q.TransactiontypeCode,
                    Checksum = ComputeSha256Hash(Convert.ToInt32(q.Amount).ToString() + q.TransactionId.ToString() + CollectSmart.Hsmv),
                    TransactionStatusCode = Consts.TransactionStatus.CodeTransactionSuccess,
                    Reference = string.Empty,
                    Method = q.Method,
                    Provider = q.Provider,
                    Createby = "system",
                    Msisdn = q.Msisdn,
                    Collectcycleid = (Guid)q.Collectcycleid,
                    TransactionSensCode = "01",
                    Collectid = (Guid)q.Collectid,
                    Collectorid = q.Collectorid,
                    Memberid = (Guid)q.Memberid,
                }).ToList();

                context.Transaction.AddRange(transact);
                await context.SaveChangesAsync();
                return new StandardResult { IsSuccess = true, Message = "Effectué" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResult { IsSuccess = false, Message = "Erreur survenue." };
            }
        }


        private async Task<CollectResultModel> UpdateCommissionMultipl(List<Models.TransactionModel> transactions)
        {
            try
            {
                var colls = transactions.Select(transaction => new Collector
                {
                    Amount = transaction.Amount,
                    Collectorid = (Guid)transaction.Collectorid,
                    CommissioIsfix = transaction.CommissionIsFix
                }).ToList();

                var addcommission = await _icollectors.UpdateCommissionMultipl(colls);
                return new CollectResultModel {IsSuccess =  addcommission.IsSuccess, Message = addcommission.Message};
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString(), ex.Message);
                return new CollectResultModel { IsSuccess = false, Message = "Erreur survenue." };
            }
        }

        private async Task<CollectResultModel> CreateMultiplCollect(List<Models.TransactionModel> transactions)
        {
            try
            {
                var md = transactions.Select(transaction => new Collect
                {
                    Syncedby = transaction.Syncedby,
                    Collectorid = (Guid)transaction.Collectorid,
                    Cycledaycount = transaction.Cycledaycount,
                    Collectcycleid = (Guid)transaction.Collectcycleid,
                    Collectid = (Guid)transaction.Collectid,
                    Memberid = (Guid)transaction.Memberid
                }).ToList();
                var res = await _icollects.CreateMultiplCollect(md);
                return new CollectResultModel {IsSuccess = res.IsSuccess, Message = res.Message };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString(), ex.Message);
                return new CollectResultModel { IsSuccess = false, Message = "Erreur survenue."};
            }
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

        public Task StopAsync(CancellationToken cancellationToken)
        {
            channel.Close();
            connection.Close();
            Serilog.Log.Error("--Application CollectPayment--: Payment Service Stopped.");
            return Task.CompletedTask;
        }
    }
}
