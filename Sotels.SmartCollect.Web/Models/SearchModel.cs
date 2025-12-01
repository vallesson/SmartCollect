namespace Sotels.SmartCollect.Web.Models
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
        public Guid? Agencyid { get; set; }
        public Guid? Locationid { get; set; }
        public string? CollectorStatus {  get; set; }
        public string? ZoneCode {  get; set; }
    }
}
