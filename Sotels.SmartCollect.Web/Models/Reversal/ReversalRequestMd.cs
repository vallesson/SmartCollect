namespace Sotels.SmartCollect.Web.Models.Reversal
{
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
    public class ReversalRequestMd
    {
        public string Provider { get; set; }
        public string? Otp { get; set; }
        public Guid ReversalId { get; set; }
        public string Msisdn { get; set; }
        public DateTime CreateDate { get; set; }
        public string Createby { get; set; }
        public string MemberFullName { get; set; }
        public string ActivityName { get; set; }
        public string? Description { get; set; }
        public string CreateDateString { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string StatusLabel { get; set; }
        public string? Updateby { get; set; }
        public decimal Amount { get; set; }
        public string ReversalStatus { get; set; }
        public Guid Memberid { get; set; }
        public Guid ActivityId { get; set; }
        public string? Checksum { get; set; }
        public string? Approbator { get; set; }
        public DateTime? Approvaldate { get; set; }
        public bool? Reversed { get; set; }
        public bool? IsMobileMoney { get; set; }
        public int? ReversalMethod { get; set; }
        public string? Documentname { get; set; }
        public byte[]? Documentcontent { get; set; }
    }

    public class RejetReversalMd
    {
        public string Description { get; set; }
        public Guid ReversalId { get; set; }
        public string Updateby { get; set; }
        public string? Otp { get; set; }
    }

    public class UploadApprobReversalDocFiles
    {
        public IFormFile File { get; set; }
        public string ReversalMd { get; set; }
    }
}
