using System.Transactions;

namespace Sotels.SmartCollect.PaymentService.Db
{
    public partial class Transaction
    {
        public Guid TransactionId { get; set; }
        public Guid? Memberid { get; set; }
        public Guid? Collectorid { get; set; }
        public Guid? Collectcycleid { get; set; }
        public Guid? Collectid { get; set; }
        public decimal Amount { get; set; }
        public DateTime? EventDate { get; set; }
        public decimal ReverseAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public DateTime Transactiondate { get; set; }
        public string TransactiontypeCode { get; set; }
        public string Provider { get; set; }
        public string TransactionSensCode { get; set; }
        public string Checksum { get; set; }
        public string Method { get; set; }
        public string Msisdn { get; set; }
        public string Reference { get; set; }
        public string TransactionStatusCode { get; set; }
		public Guid? ReversalId { get; set; }
        public string Createby { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string? Updateby { get; set; }
        public virtual TransactionStatus TransactionStatusCodeNavigation { get; set; }
        public virtual Transactiontype TransactiontypeCodeNavigation { get; set; }
        public virtual TransactionSens TransactionSensCodeNavigation { get; set; }
		public virtual ReversalRequest ReversalRequest { get; set; }
	}
}
