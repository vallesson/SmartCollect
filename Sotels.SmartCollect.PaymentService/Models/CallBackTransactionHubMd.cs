namespace Sotels.SmartCollect.PaymentService.Models
{
    public class CallBackTransactionHubMd
    {
        public Guid? MerchantId { get; set; }
        public string TransactionReference { get; set; }
        public string CodeTransactionStatus { get; set; }
        public string? ApiKey { get; set; }
        public Guid? ReversalId { get; set; }
        public string? Reversalstatus { get; set; }
        public string? Description { get; set; }
    }
    public class ReponseCallBackHub
    {
        public string TenantHost { get; set; }
        public string xtenantkey { get; set; }
        public string xmerchantkey { get; set; }
        public Guid ReversalId { get; set; }
        public string ConnectionString { get; set; }
        public string TransactionReference { get; set; }
        public string CodeTransactionStatus { get; set; }
        public string Action { get; set; }
        public string Reversalstatus { get; set; }
    }
}
