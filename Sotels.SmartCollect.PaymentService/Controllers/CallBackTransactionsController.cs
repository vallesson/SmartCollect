using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client;
using Sotels.SmartCollect.PaymentService.Consts;
using Sotels.SmartCollect.PaymentService.Interfaces;
using Sotels.SmartCollect.PaymentService.Models;
using Sotels.SmartCollect.PaymentService.Models.RabbitMq;

namespace Sotels.SmartCollect.PaymentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CallBackTransactionsController : ControllerBase
    {
        private readonly ITransaction _transaction;
        private readonly string hostname;
        private readonly int port;
        private readonly string username;
        private readonly string password;
        public CallBackTransactionsController(ITransaction transaction, IOptions<RabbitMqConfiguration> rabbitMqOptions)
        {
            _transaction = transaction;
            hostname = rabbitMqOptions.Value.Hostname;
            port = rabbitMqOptions.Value.Port;
            username = rabbitMqOptions.Value.UserName;
            password = rabbitMqOptions.Value.Password;
        }

        [HttpPost("UpdateTransaction")]
        public async Task<ActionResult> CallBackTransaction(CallBackTransactionHubMd callBackTransactionHubMd)
        {

            try
            {
                ReponseCallBackHub reponseCallBackHub = new()
                {
                    Action = Const.ActionTransfert,
                    TransactionReference = callBackTransactionHubMd.TransactionReference,
                    CodeTransactionStatus = callBackTransactionHubMd.CodeTransactionStatus
                };

                await EnqueueCallBack(reponseCallBackHub);

                return Ok(new { Message = "Mise à jour en cours.", IsSuccess = false });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.InnerException, ex.Message);
                return Ok(new { Message = "Erreur survenue.", IsSuccess = false });
            }
        }

        public async Task<bool> EnqueueCallBack(Models.ReponseCallBackHub reponseCallBackHub)
        {

            try
            {
                var factory = new ConnectionFactory() { HostName = hostname, Port = port, UserName = username, Password = password };

                using (var connection = factory.CreateConnection())
                using (var channel = connection.CreateModel())
                {
                    channel.QueueDeclare(queue: Const.reponseequeuCallBack, durable: false, exclusive: false, autoDelete: false, arguments: null);
                    var json = JsonConvert.SerializeObject(reponseCallBackHub);
                    var body = System.Text.Encoding.UTF8.GetBytes(json);
                    channel.BasicPublish(exchange: "", routingKey: Const.reponseequeuCallBack, basicProperties: null, body: body);
                }

                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.InnerException, ex.Message);
                return false;

            }
        }


    }
}
