namespace Sotels.SmartCollect.PaymentService.Models.RabbitMq
{
    public class IntentModel
    {
        public List<TransactionModel> transactionModels { get; set; }
        public string reference { get; set; }
        //  public string purchaseReference { get; set; }
        public decimal amount { get; set; }
        public int Cycledaycount { get; set; }
        public decimal reversaleamount { get; set; }
        public decimal RatecomissionCollector { get; set; }
        public Guid Collectcycleid { get; set; }
        public Guid Memberid { get; set; }
        public Guid Collectorid { get; set; }
        public decimal AmountcomissionCollector { get; set; }
        public bool CommissionIsFix { get; set; }
        //  public string currency { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string otp { get; set; }
        public string msisdn { get; set; }
        public string tenant { get; set; }
        public string connectionString { get; set; }
        public string xtenantKey { get; set; }
        public string xmerchantKey { get; set; }
        public Guid TransactionId { get; set; }
        public string ApiKey { get; set; }
        public string MarchantId { get; set; }
        public string CountryIsoCode { get; set; }
        public string Action { get; set; }  
    }
}
