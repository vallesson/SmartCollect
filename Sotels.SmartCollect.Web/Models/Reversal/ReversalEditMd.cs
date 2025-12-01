namespace Sotels.SmartCollect.Web.Models.Reversal
{
    public class ReversalEditMd
    {
        public Guid ReversalId { get; set; }
        public string Provider { get; set; }
        public string Msisdn { get; set; }
        public string? Updateby { get; set; }
        public decimal Amount { get; set; }
        public Guid Memberid { get; set; } 
    }
}
