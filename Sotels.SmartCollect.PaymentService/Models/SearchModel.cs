namespace Sotels.SmartCollect.PaymentService.Models
{
    public class SearchModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Guid Memberid { get; set; }
        public Guid Collectorid { get; set; }
        public Guid Collectid { get; set; }
        public Guid ActivityId { get; set; }
        public string? Login { get; set; }   
    }
}
