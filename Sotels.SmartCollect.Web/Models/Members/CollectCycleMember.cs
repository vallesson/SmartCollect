namespace Sotels.SmartCollect.Web.Models.Members
{
    public class ReversalRequestDto
    {
        public string Operator { get; set; }
        public string PhoneNumber { get; set; }
        public decimal Amount { get; set; }
        public string Otp { get; set; }
        public Guid Memberid { get; set; }
        public Guid ActivityId { get; set; }
    }
    public class MemberPaymentSummaryDto
    {
        public Guid MemberId { get; set; }
        public string MemberName { get; set; }
        public int PaymentCount { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalToPay { get; set; }
        public string Status { get; set; }
        public string NbrePaiement { get; set; }
        public string PaiementTotal { get; set; }
    }
    public class CollectCycleMember
    {
        public Guid Memberid { get; set; }
        public Guid ActivityId { get; set; }
        public Guid Collectcycleid { get; set; }
        public bool Isclosed { get; set; }
        public decimal Stake { get; set; }
        public int Cycledaycount { get; set; }
        public decimal Negociatedcomission { get; set; }
        public bool IsTontine { get; set; }
        public string Name { get; set; }
    }
}
