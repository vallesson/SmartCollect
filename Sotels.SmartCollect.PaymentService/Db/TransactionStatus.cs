namespace Sotels.SmartCollect.PaymentService.Db
{
    public partial class TransactionStatus
    {
        public TransactionStatus()
        {
            Transaction = new HashSet<Transaction>();
        }

        public string TransactionStatusCode { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Transaction> Transaction { get; set; }
    }
}
