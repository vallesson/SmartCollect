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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Sotels.SmartCollect.PaymentService.Services
{
    public class ReponseCallBackHub : IHostedService
    {
        private readonly ILogger<ReponseCallBackHub> _logger;
        private RabbitMQ.Client.IModel channel;
        private IConnection connection;
        private readonly string hostname;
        private readonly int port;
        private readonly string username;
        private readonly string password;
        private readonly IServiceProvider serviceProvider;
        private string Reference;

        public ReponseCallBackHub(IOptions<RabbitMqConfiguration> rabbitMqOptions, IServiceProvider serviceProvider, ILogger<ReponseCallBackHub> logger)
        {
            hostname = rabbitMqOptions.Value.Hostname;
            port = rabbitMqOptions.Value.Port;
            username = rabbitMqOptions.Value.UserName;
            password = rabbitMqOptions.Value.Password;
            this.serviceProvider = serviceProvider;
            _logger = logger;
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
            channel.QueueDeclare(queue: Const.reponseequeuCallBack, durable: false, exclusive: false, autoDelete: false, arguments: null);
        }

        private void Connection_ConnectionShutdown(object sender, ShutdownEventArgs e)
        {
            _logger.LogWarning("Connection Shut Down reponseequeuCallBack");

        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                var consumer = new EventingBasicConsumer(channel);
                consumer.Received += async (model, ea) =>
                {

                    using var scope = this.serviceProvider.CreateScope();
                    var body = ea.Body;
                    var message = Encoding.UTF8.GetString(body.ToArray());
                    var receivedata = JsonConvert.DeserializeObject<Models.ReponseCallBackHub>(message);
                    var dbcontext = scope.ServiceProvider.GetService<sc_paymentContext>();
                    var transactService = scope.ServiceProvider.GetRequiredService<ITransaction>();

                    await UpdateTransactionStatus(receivedata, dbcontext, transactService);
                    


                };
                channel.BasicConsume(queue: Const.reponseequeuCallBack, autoAck: true, consumer: consumer);

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);

            }
        }

        //******* Update transaction Status 
        public async Task<bool> UpdateTransactionStatus(Models.ReponseCallBackHub reponseCallBackHub, sc_paymentContext dbcontext, ITransaction transactionservice)
        {
            try
            {
                var transaction = dbcontext.Transaction.FirstOrDefault(t => t.TransactionId.ToString() == reponseCallBackHub.TransactionReference);
                if (transaction == null)
                {
                    return false;                   
                }

                transaction.TransactionStatusCode = reponseCallBackHub.CodeTransactionStatus;
                var reverfound = await dbcontext.ReversalRequest.FindAsync(transaction.ReversalId);
                if (reverfound != null)
                {
                    reverfound.ReversalStatus = reponseCallBackHub.CodeTransactionStatus;
                    if (reponseCallBackHub.CodeTransactionStatus == Consts.CodeTransaction.CodeTransactionSuccess)
                    {
                        reverfound.Reversed = true;
                        reverfound.ReversalStatus = StatusReversal.Paye;
                    }


                    var membersWithoutReversal = await transactionservice.GetMembersWithoutReversal(reverfound.ActivityId);

                    if (!membersWithoutReversal.Any()) // Si tous les membres ont été reversés
                    {
                        var activity = await transactionservice.GetSingleActivity(reverfound.ActivityId);
                        if (activity != null && activity.Isactive)
                        {
                            activity.Isactive = false;
                            activity.UpdateDate = DateTime.Now;
                            activity.EndDate = DateTime.Now;
                            await transactionservice.UpdateActivity(activity); // Désactivation de l'activité
                            Serilog.Log.Information($"Activité {activity.ActivityId} désactivée avec succès.");
                        }

                    }
                    
                }
                else
                {
                    if(transaction.TransactionStatusCode == Consts.CodeTransaction.CodeTransactionSuccess)
                    {
                        Models.TransactionModel trans = new()
                        {
                            Amount = transaction.Amount,
                            TransactiontypeCode = TransactionTypeCode.MobileMoney,
                            TransactionStatusCode = reponseCallBackHub.CodeTransactionStatus,
                            Reference = reponseCallBackHub.TransactionReference,
                        };

                        await UpdatePaymentStatus(trans);
                    }
                }

                await dbcontext.SaveChangesAsync();


                return true;


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return false;
            }
        }


        //**** Mise à jour dun paiement
        public async Task UpdatePaymentStatus(Models.TransactionModel transaction)
        {
            await EnqueueResponseTransaction(transaction);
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
            return Task.CompletedTask;
        }


    }
}
