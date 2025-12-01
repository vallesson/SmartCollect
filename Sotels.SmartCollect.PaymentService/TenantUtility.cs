using Microsoft.AspNetCore.Connections;
using Newtonsoft.Json;
using Sotels.SmartCollect.PaymentService.Models.RabbitMq;
using System.Text;
using RabbitMQ.Client;

namespace Sotels.SmartCollect.PaymentService
{
    public class TenantUtility
    {
        //************ Payment ******
        public static async Task<bool> EnqueueTransaction(Models.RabbitMq.IntentModel bodyModel, RabbitMqConfiguration mqConfiguration, string queueName)
        {
            return await EnqueuDataToMQ<IntentModel>(mqConfiguration, queueName, bodyModel);
        }
        public static async Task<bool> EnqueuDataToMQ<T>(RabbitMqConfiguration mqConfiguration, string queueName, T bodyModel)
        {
            try
            {
                var factory = new ConnectionFactory()
                {
                    HostName = mqConfiguration.Hostname,
                    Port = mqConfiguration.Port,
                    UserName = mqConfiguration.UserName,
                    Password = mqConfiguration.Password
                };

                using (var connection = factory.CreateConnection())
                using (var channel = connection.CreateModel())
                {
                    channel.QueueDeclare(queue: queueName, durable: false, exclusive: false, autoDelete: false, arguments: null);

                    var json = JsonConvert.SerializeObject(bodyModel);
                    var body = Encoding.UTF8.GetBytes(json);

                    channel.BasicPublish(exchange: "", routingKey: queueName, basicProperties: null, body: body);
                }
                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return false;
            }
        }
    }
}
