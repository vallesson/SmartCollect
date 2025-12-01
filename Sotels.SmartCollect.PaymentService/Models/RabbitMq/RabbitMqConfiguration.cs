namespace Sotels.SmartCollect.PaymentService.Models.RabbitMq
{
    public class RabbitMqConfiguration
    {
        public string Hostname { get; set; }
        public int Port { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }
    }
    public class RabbitMqReceiverConfiguration
    {
        public string Hostname { get; set; }
        public int Port { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }
    }
}
