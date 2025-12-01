namespace Sotels.SmartCollect.PaymentService.Models
{
    public class ResultMobileTransaction
    {
        public string Message { set; get; }
        public bool IsSuccess { set; get; }
        public TransactionModel Transaction { set; get; }
    }
}
