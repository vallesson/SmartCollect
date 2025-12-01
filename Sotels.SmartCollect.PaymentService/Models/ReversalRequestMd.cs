namespace Sotels.SmartCollect.PaymentService.Models
{
    public class PayOutMd
    {
        public string CountryIsoCode { get; set; }
        public int ReversalMethod { get; set; }
        public string TargetName { get; set; }
        public bool Reversed { get; set; }
        public string Payment_method { get; set; }
        public string TargetSurname { get; set; }
        public string TargetEmail { get; set; }
        public string Msisdn { get; set; }
        public string ReversedBy { get; set; }
        public string RefTranfer { get; set; }
        public string ProviderName { get; set; }
        public string MethodType { get; set; }
        public string Currency { get; set; }
        public decimal TotalAmount { get; set; }
        public string Description { get; set; }
        public DateTime ReversalDate { get; set; }
        public Guid ReversalId { get; set; }
        public Guid? MerchantId { get; set; }
        public string Documentname { get; set; }
        public byte[] Documentcontent { get; set; }
        public string Approbator { get; set; }
        public DateTime? Approvaldate { get; set; }
        public List<Models.ReversalRequestDetailMd> reversalRequestDetailMd { get; set; }
        public string MerchantApp { get; set; }
        public bool GoChapByRetail { get; set; }
        public bool DirectTransfert { get; set; }
        public string xmerchantkey { get; set; }
    }
    public class CreateReversalRequestMd
    {
        public string Provider { get; set; }
        public Guid ReversalId { get; set; }
        public string Createby { get; set; }
        public string Msisdn { get; set; }
        public string ReversalStatus { get; set; }
        public DateTime CreateDate { get; set; }
        public Guid Memberid { get; set; }
        public Guid ActivityId { get; set; }
        public decimal Amount { get; set; }
    }
    public class RejetReversalMd
    {
        public string Description { get; set; }
        public Guid ReversalId { get; set; }
        public string Updateby { get; set; }
        public string? Otp { get; set; }
    }

    public class ReversalEditMd
    {
        public Guid ReversalId { get; set; }
        public string Provider { get; set; }
        public string Msisdn { get; set; }
        public string? Updateby { get; set; }
        public decimal Amount { get; set; }
        public Guid Memberid { get; set; }
    }
    public class ReversalRequestMd
    {
        public string Provider { get; set; }
        public string? Otp { get; set; }
        public Guid ReversalId { get; set; }
        public string Msisdn { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateDateString { get; set; }
        public string Createby { get; set; }
        public string? Description { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string? Updateby { get; set; }
        public decimal Amount { get; set; }
        public string ReversalStatus { get; set; }
        public string StatusLabel { get; set; }
        public Guid Memberid { get; set; }
        public Guid ActivityId { get; set; }
        public string? Checksum { get; set; }
        public string MemberFullName { get; set; }  
        public string ActivityName { get; set; }
        public string? Approbator { get; set; }
        public DateTime? Approvaldate { get; set; }
        public bool? Reversed { get; set; }
        public bool? IsMobileMoney { get; set; }
        public int? ReversalMethod { get; set; }
        public string? Documentname { get; set; }
        public byte[]? Documentcontent { get; set; }
    }

    public class ReversalRequestDetailMd
    {
        public string TransactionReference { get; set; }
        public Guid ReversalRequestId { get; set; }
        public decimal Amount { get; set; }
        public decimal ReversalAmount { get; set; }
        public Guid BeneficiaryId { get; set; }
    }
}
