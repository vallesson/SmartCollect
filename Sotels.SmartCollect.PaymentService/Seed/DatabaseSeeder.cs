using Serilog;
using Sotels.SmartCollect.PaymentService.Db;

namespace Sotels.SmartCollect.PaymentService.Seed
{
    public class DatabaseSeeder
    {
        public static void seedTransactionSens(sc_paymentContext context)
        {
            try
            {
                if (context.TransactionSens.Any())
                    return;

                if (!File.Exists(@"Seed/TransactionSens.json"))
                {
                    Log.Warning("TransactionSens seeding file not available");
                    return;
                }

                var jsonText = File.ReadAllText("Seed/TransactionSens.json");
                var transSens = Newtonsoft.Json.JsonConvert.DeserializeObject<IEnumerable<TransactionSens>>(jsonText);
                var entities = transSens.Select(s => new Db.TransactionSens
                {
                    Name = s.Name, TransactionSensCode = s.TransactionSensCode
                }).ToList();
                context.AddRange(entities);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
            }

        }

        public static void seedTransactionStatus(sc_paymentContext context)
        {
            try
            {
                if (context.TransactionStatus.Any())
                    return;

                if (!File.Exists(@"Seed/TransactionStatus.json"))
                {
                    Log.Warning("TransactionStatus seeding file not available");
                    return;
                }

                var jsonText = File.ReadAllText("Seed/TransactionStatus.json");
                var transStatus = Newtonsoft.Json.JsonConvert.DeserializeObject<IEnumerable<TransactionStatus>>(jsonText);
                var entities = transStatus.Select(s => new Db.TransactionStatus
                {
                    Name = s.Name,
                    TransactionStatusCode = s.TransactionStatusCode
                }).ToList();
                context.AddRange(entities);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
            }

        }

        public static void seedTransactionType(sc_paymentContext context)
        {
            try
            {
                if (context.Transactiontype.Any())
                    return;

                if (!File.Exists(@"Seed/TransactionType.json"))
                {
                    Log.Warning("TransactionType seeding file not available");
                    return;
                }

                var jsonText = File.ReadAllText("Seed/TransactionType.json");
                var transStatus = Newtonsoft.Json.JsonConvert.DeserializeObject<IEnumerable<Transactiontype>>(jsonText);
                var entities = transStatus.Select(s => new Db.Transactiontype
                {
                    Name = s.Name,
                    TransactiontypeCode = s.TransactiontypeCode
                }).ToList();
                context.AddRange(entities);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
            }

        }
    }
}
