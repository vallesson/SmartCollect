namespace Sotels.SmartCollect.PaymentService.Models
{
    public class StandardResult
    {
        public string Message { set; get; }
        public string status { set; get; }
        public bool IsSuccess { set; get; }
        public string TransactionReference { get; set; }
    }
    public class OperationResultModel
    {
        public bool success { get; set; }
        public string message { get; set; }
        public string yourReference { get; set; }
        public string ourReference { get; set; }
    }
    public class VerificationModelPaiement
    {
        public string message { get; set; }
        public string yourReference { get; set; }
        public decimal amount { get; set; }
        public string status { get; set; }
        public string description { get; set; }
    }
}
