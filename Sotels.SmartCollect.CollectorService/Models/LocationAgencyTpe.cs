namespace Sotels.SmartCollect.CollectorService.Models
{
    public class LocationAgencyTpe
    {
        public string DatecreationString { get; set; }
        public string Posid { get; set; }
        public string Serialnumber { get; set; }
        public DateTime Datecreation { get; set; }
        public string AgencyName { get; set; }
        public string AgentName { get; set; }
        public string LocationName { get; set; }
        public string Description { get; set; }
        public string StatusPosCode { get; set; }
        public string CreateBy { get; set; }
        public string Imei { get; set; }
        public Guid Locationcid { get; set; }
        public Guid Agencyid { get; set; }
        public string StatuLabel { get; set; }
    }
}
