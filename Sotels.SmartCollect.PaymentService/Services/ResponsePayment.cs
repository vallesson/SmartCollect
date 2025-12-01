

using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using Sotels.SmartCollect.PaymentService.Consts;
using Sotels.SmartCollect.PaymentService.Db;
using Sotels.SmartCollect.PaymentService.Interfaces;
using Sotels.SmartCollect.PaymentService.Models.RabbitMq;
using RabbitMQ.Client.Events;
using System.Text;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using System.Transactions;
using System.Security.Cryptography;

namespace Sotels.SmartCollect.PaymentService.Services
{
    public class ResponsePayment : IHostedService
    {
        private readonly sc_paymentContext _context;
        private RabbitMQ.Client.IModel channel;
        private IConnection connection;
        private readonly string hostname;
        private readonly int port;

        private readonly string username;
        private readonly string password;
        private readonly IServiceProvider serviceProvider;
        private string Reference;
        private Models.RabbitMq.IntentModel intent;

        public ResponsePayment(IOptions<RabbitMqConfiguration> rabbitMqOptions, IServiceProvider serviceProvider)
        {
            hostname = rabbitMqOptions.Value.Hostname;
            port = rabbitMqOptions.Value.Port;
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
            channel.QueueDeclare(queue: Queues.paymentResponse, durable: false, exclusive: false, autoDelete: false, arguments: null);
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
                        var transactiondetails = JsonConvert.DeserializeObject<Models.TransactionModel>(message);

                        var dbcontext = scope.ServiceProvider.GetService<sc_paymentContext>();

                        var transactionFound = await dbcontext.Transaction.Where(e => e.TransactionId == Guid.Parse(transactiondetails.Reference)).FirstOrDefaultAsync();
                        if (transactionFound != null)
                        {
                            transactionFound.TransactionStatusCode = transactiondetails.TransactionStatusCode;

                            if (transactionFound.TransactionStatusCode == Consts.TransactionStatus.CodeTransactionSuccess)
                            {
                                decimal commission = transactiondetails.AmountcomissionCollector;

                                if (!transactiondetails.CommissionIsFix)//*** Si la commission du collecteur n'est pas fixe
                                { 
                                    
                                        commission = (transactiondetails.RatecomissionCollector * transactionFound.Amount) / 100;
                               }


                                    transactionFound.CommissionAmount = commission;
                                    transactiondetails.AmountcomissionCollector = commission;
                                    await EnqueueResponsepayment(transactiondetails);                                
                               
                            }
                            await dbcontext.SaveChangesAsync();
                        }


                    };
                   
                };
                channel.BasicConsume(queue: Queues.paymentResponse, autoAck: true, consumer: consumer);

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);               
            }
        }

        public async Task<bool> EnqueueResponsepayment(Models.TransactionModel transaction)
        {

            try
            {
                var factory = new ConnectionFactory() { HostName = hostname, Port = port, UserName = username, Password = password };

                using (var connection = factory.CreateConnection())
                using (var channel = connection.CreateModel())
                {
                    channel.QueueDeclare(queue: Queues.enqueueCollect, durable: false, exclusive: false, autoDelete: false, arguments: null);
                    var json = JsonConvert.SerializeObject(transaction);
                    var body = System.Text.Encoding.UTF8.GetBytes(json);
                    channel.BasicPublish(exchange: "", routingKey: Queues.enqueueCollect, basicProperties: null, body: body);
                }

                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return false;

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
            Serilog.Log.Information("--Application CollectPayment--: Payment Service Stopped.");
            return Task.CompletedTask;
        }
    }
}
