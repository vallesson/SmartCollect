namespace Sotels.SmartCollect.CollectorService.Models
{
    public class SearchModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Guid? Agencyid { get; set; }
        public Guid? Locationid { get; set; }
        public string? CollectorStatus { get; set; }
    }
}
