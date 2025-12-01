namespace Sotels.SmartCollect.CollectorService.Models
{
    public class Zone
    {
        public string Zonecode { get; set; }
        public string Name { get; set; }
        public string StatusString {  get; set; }   
        public string CollectorName { get; set; }
        public Guid Collectorid { get; set; }
        public Guid Agencyid { get; set; }
        public string AgencyName { get; set; }
    }
}
