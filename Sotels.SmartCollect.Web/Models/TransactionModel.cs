
namespace Sotels.SmartCollect.Web.Models
{
    public class TransactionQuery
    {
        public TransactionQuery()
        {
            StartDate = DateTime.Now.Date.AddDays(-1);
            EndDate = DateTime.Now.Date;
            Collectorid = Guid.Empty;
            Memberid = Guid.Empty;
        }
        public Guid Collectorid { get; set; }
        public Guid Memberid { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
    public class TransactionModel
    {
        public decimal RatecomissionCollector {  get; set; }    
        public decimal AmountcomissionCollector {  get; set; }    
        public bool CommissionIsFix { get; set; } 
        public int Cycledaycount { get; set; }
        public Guid TransactionId { get; set; }
        public string Syncedby { get; set; }
        public Guid Memberid { get; set; }
        public Guid Collectcycleid { get; set; }
        public Guid Collectorid { get; set; }
        public Guid Collectid { get; set; }
        public decimal Amount { get; set; }
        public DateTime Transactiondate { get; set; }
        public string TransactiontypeCode { get; set; }
        public string? TransactionSensCode { get; set; }
        public string? Checksum { get; set; }
        public string? Method { get; set; }
        public string? Msisdn { get; set; }
        public string? Reference { get; set; }
        public string Provider { get; set; }
        public string? Otp { get; set; }
        public string? TransactionStatusCode { get; set; }
 
    }
 
}
