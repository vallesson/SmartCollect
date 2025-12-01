namespace Sotels.SmartCollect.PaymentService.Models
{
    public class TransactionSearchMd
    {
        public Guid TransactionId { get; set; }
        public Guid Memberid { get; set; }
        public Guid Collectcycleid { get; set; }
        public Guid Collectorid { get; set; }
        public Guid Collectid { get; set; }
        public string Provider { get; set; }
        public decimal Amount { get; set; }
        public DateTime? EventDate { get; set; }
        public DateTime Transactiondate { get; set; }
        public string EventDateString { get; set; } 
        public string TransactionStatusCode { get; set; }
        public string? Method { get; set; }
        public string? Msisdn { get; set; }
        public string Status { get; set; }
        public string TransactiondateString { get; set; }
        public string CollectorName {  get; set; }  
        public string MemberName {  get; set; } 
        public string TransactType { get; set; }    
    }
}
