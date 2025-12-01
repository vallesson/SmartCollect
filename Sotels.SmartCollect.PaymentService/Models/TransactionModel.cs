using Sotels.SmartCollect.PaymentService.Db;

namespace Sotels.SmartCollect.PaymentService.Models
{
    public class TransactionModel
    {
        public string ChannelCode {  get; set; }
        public string? Login {  get; set; }
        public Guid? ActivityId { get; set; }
        public decimal RatecomissionCollector {  get; set; }    
        public decimal AmountcomissionCollector {  get; set; }    
        public bool CommissionIsFix { get; set; }
        public DateTime? EventDate { get; set; }
        public int Cycledaycount { get; set; }
        public Guid? TransactionId { get; set; }
        public string Syncedby { get; set; }
        public Guid? Memberid { get; set; }
        public Guid? Collectcycleid { get; set; }
        public Guid? Collectorid { get; set; }
        public Guid? Collectid { get; set; }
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
        public virtual TransactionStatus? TransactionStatusCodeNavigation { get; set; }
        public virtual Transactiontype? TransactiontypeCodeNavigation { get; set; }
        public virtual TransactionSens? TransactionSensCodeNavigation { get; set; }
    }
    public class Collect
    {
        public Guid Collectid { get; set; }
        public Guid Memberid { get; set; }
        public Guid Collectorid { get; set; }
        public DateTime? Syncdate { get; set; }
        public string? Syncedby { get; set; }
        public int Cycledaycount { get; set; }
        public DateTime? Collectdate { get; set; }
        public Guid Collectcycleid { get; set; }
        public decimal Collectedamount { get; set; }
    }
}
