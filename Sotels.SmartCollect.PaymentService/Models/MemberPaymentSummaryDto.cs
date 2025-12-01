namespace Sotels.SmartCollect.PaymentService.Models
{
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
        public int PaymentStep { get; set; }    
    }
}
