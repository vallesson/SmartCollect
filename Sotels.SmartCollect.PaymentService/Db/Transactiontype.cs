namespace Sotels.SmartCollect.PaymentService.Db
{
    public partial class Transactiontype
    {
        public Transactiontype()
        {
            Transaction = new HashSet<Transaction>();
        }

        public string TransactiontypeCode { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Transaction> Transaction { get; set; }
    }
}
