
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Sotels.SmartCollect.PaymentService.Consts;
using Sotels.SmartCollect.PaymentService.Db;
using Sotels.SmartCollect.PaymentService.Interfaces;
using Sotels.SmartCollect.PaymentService.Models;
using Sotels.SmartCollect.PaymentService.Models.RabbitMq;
using System.Text;

namespace Sotels.SmartCollect.PaymentService.Services
{
    public class EnqueuePayment : IHostedService
    {
        private readonly sc_paymentContext _context;
        private readonly IGateway _igateway;
        private RabbitMQ.Client.IModel channel;
        private IConnection connection;
        private readonly string hostname;
        private readonly int port;
        private readonly string username;
        private readonly string password;
        private readonly IServiceProvider serviceProvider;
        private string Reference;
        private Models.RabbitMq.IntentModel intent;

        public EnqueuePayment(IOptions<RabbitMqConfiguration> rabbitMqOptions, IServiceProvider serviceProvider, IGateway igateway)
        {

            hostname = rabbitMqOptions.Value.Hostname;
            port = rabbitMqOptions.Value.Port;
            username = rabbitMqOptions.Value.UserName;
            password = rabbitMqOptions.Value.Password;
            this.serviceProvider = serviceProvider;
            _igateway = igateway;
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
            channel.QueueDeclare(queue: Queues.payment, durable: false, exclusive: false, autoDelete: false, arguments: null);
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

                    var body = ea.Body;
                    var message = Encoding.UTF8.GetString(body.ToArray());
                    var intentModelReceived = JsonConvert.DeserializeObject<Models.RabbitMq.IntentModel>(message);

                    // Effectuer la transaction vers le gateway
                    if (intentModelReceived != null && intentModelReceived.Action == Const.ActionTransfert)
                    {
                        await PayOutAsync(intentModelReceived);
                    }
                    else if (intentModelReceived != null && intentModelReceived.Action == Const.ActionPayment)
                    {
                        await PaymentToGatewayAsync(intentModelReceived);
                    }

                };
                channel.BasicConsume(queue: Queues.payment, autoAck: true, consumer: consumer);

                await Task.CompletedTask;

            }

            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);

            }
        }

        public async Task<bool> PayOutAsync(Models.RabbitMq.IntentModel intentModel)
        {
            try
            {
                intent = intentModel;
                string resApiKey = intentModel.xtenantKey;
                string resMerchantId = intentModel.xmerchantKey;

                PayOutMd payOutMd = new()
                {
                    Msisdn = intentModel.msisdn,
                    RefTranfer = intentModel.reference,
                    ProviderName = intentModel.name,
                    TotalAmount = intentModel.amount,
                    Currency = string.Empty,
                    Approbator = string.Empty,
                    MethodType = string.Empty,
                    ReversalDate = DateTime.Now,
                    TargetEmail = string.Empty,
                    Description = string.Empty,
                    MerchantApp = string.Empty,
                    Documentcontent = Array.Empty<byte>(),
                    xmerchantkey = string.Empty,
                    TargetName = string.Empty,
                    CountryIsoCode = string.Empty,
                    Payment_method = string.Empty,
                    Documentname = string.Empty,
                    reversalRequestDetailMd = new List<ReversalRequestDetailMd>(),
                    ReversedBy = string.Empty,
                    TargetSurname = string.Empty,

                };

                OperationResultModel res = await _igateway.PayOut(resApiKey, resMerchantId, payOutMd);
                return res.success;
            }

            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return false;
            }
        }

        public async Task<bool> PaymentToGatewayAsync(Models.RabbitMq.IntentModel intentModel)
        {
            try
            {
                intent = intentModel;
                string resApiKey = intentModel.xtenantKey;
                string resMerchantId = intentModel.xmerchantKey;

                // paiement via cinetpay
                OperationResultModel res = await _igateway.TransactionCinetPay(resApiKey, resMerchantId, intentModel);

                Reference = res.ourReference;

                // temps d'attente avant verification du status
                //var t = Task.Run(async delegate
                //{
                //    await Task.Delay(5000);

                //});
                //t.Wait();

                //   await VerificationTransactionStatus(resApiKey, resMerchantId, Reference);

                return res.success;
            }

            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return false;
            }
        }

        public async Task VerificationTransactionStatus(string xtenantkey, string xmerchantkey, string id)
        {
            try
            {
                Models.VerificationModelPaiement res = await _igateway.VerificationPaiment(xtenantkey, xmerchantkey, id);

                do
                {
                    // temps d'attente avant verification du status
                    var t = Task.Run(async delegate
                    {
                        await Task.Delay(3000);

                    });
                    t.Wait();
                    res = await _igateway.VerificationPaiment(xtenantkey, xmerchantkey, id);

                    // condition
                } while (res.status == Consts.TransactionStatus.CodeTransactionIsPending);

                Models.TransactionModel transaction = new TransactionModel
                {
                    Amount = res.amount,
                    TransactiontypeCode = TransactionTypeCode.MobileMoney,
                    TransactionStatusCode = res.status,
                    Method = intent.type,
                    Msisdn = intent.msisdn,
                    Provider = intent.name,
                    Collectcycleid = intent.Collectcycleid,
                    Cycledaycount = intent.Cycledaycount,
                    Collectorid = intent.Collectorid,
                    Memberid = intent.Memberid,
                    RatecomissionCollector = intent.RatecomissionCollector,
                    AmountcomissionCollector = intent.AmountcomissionCollector,
                    CommissionIsFix = intent.CommissionIsFix,
                    Reference = res.yourReference,
                };



                switch (res.status)
                {
                    case Consts.TransactionStatus.CodeTransactionSuccess:

                        await EnqueueResponseTransaction(transaction);
                        break;

                    case Consts.TransactionStatus.CodeTransactionCanceled:

                        await EnqueueResponseTransaction(transaction);
                        break;

                    case Consts.TransactionStatus.CodeTransactionIsPending:
                        break;

                    case Consts.TransactionStatus.CodeTransactionFailed:
                        await EnqueueResponseTransaction(transaction);

                        break;
                }

            }

            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);

            }
        }

        // enqueue la reponse
        public async Task<bool> EnqueueResponseTransaction(Models.TransactionModel intentModel)
        {
            try
            {
                var factory = new ConnectionFactory() { HostName = hostname, Port = port, UserName = username, Password = password };

                using (var connection = factory.CreateConnection())
                using (var channel = connection.CreateModel())
                {
                    channel.QueueDeclare(queue: Queues.paymentResponse, durable: false, exclusive: false, autoDelete: false, arguments: null);

                    var json = JsonConvert.SerializeObject(intentModel);
                    var body = Encoding.UTF8.GetBytes(json);

                    channel.BasicPublish(exchange: "", routingKey: Queues.paymentResponse, basicProperties: null, body: body);
                }

                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return false;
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
