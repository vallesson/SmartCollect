namespace Sotels.SmartCollect.PaymentService.Db
{
    public class TransactionSens
    {
        public TransactionSens()
        {
            Transaction = new HashSet<Transaction>();
        }
        public string TransactionSensCode { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Transaction> Transaction { get; set; }
    }
}
