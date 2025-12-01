
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Sotels.SmartCollect.CollectorService.Const;
using Sotels.SmartCollect.CollectorService.Db;
using Sotels.SmartCollect.CollectService.Models.RabbitMq;
using System.Text;

namespace Sotels.SmartCollect.CollectorService.Services
{
    public class enqueueSaveCommission : IHostedService
    {

        private RabbitMQ.Client.IModel channel;
        private IConnection connection;
        private readonly string hostname;
        private readonly int port;
        private readonly string username;
        private readonly string password;
        private readonly IServiceProvider serviceProvider;
        private string Reference;

        
        public enqueueSaveCommission(IOptions<RabbitMqConfiguration> rabbitMqOptions, IServiceProvider serviceProvider)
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
                Password = password

            };

            connection = factory.CreateConnection();
            connection.ConnectionShutdown += Connection_ConnectionShutdown;
            channel = connection.CreateModel();
            channel.QueueDeclare(queue: Queues.enqueueSaveCommission, durable: false, exclusive: false, autoDelete: false, arguments: null);
        }
        private void Connection_ConnectionShutdown(object sender, ShutdownEventArgs e)
        {
            Serilog.Log.Error("Connection Shut Down CollectorService");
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
                        var transaction = JsonConvert.DeserializeObject<Models.TransactionModel>(message);

                        var dbcontext = scope.ServiceProvider.GetService<sc_collectorContext>();

                        var coll = await dbcontext.Collector.FirstOrDefaultAsync(e=> e.Collectorid == transaction.Collectorid);
                        if(coll != null)
                        {
                            coll.CollectorCommission += ((transaction.Amount * coll.RateCommission) / 100);
                        }
                        await dbcontext.SaveChangesAsync();

                    };
                   
                };
                channel.BasicConsume(queue: Queues.enqueueSaveCommission, autoAck: true, consumer: consumer);
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            channel.Close();
            connection.Close();
            Serilog.Log.Information("--Application CollectorService--: Collect Service Stopped.");
            return Task.CompletedTask;
        }
    }
}
