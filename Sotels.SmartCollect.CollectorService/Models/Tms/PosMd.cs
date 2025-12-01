namespace Sotels.SmartCollect.CollectorService.Models.Tms
{
    public class StatusPosMd
    {
        public string StatusPosCode { get; set; }
        public string Value { get; set; }
    }
    public class PosMd
    {
        public string? Action { get; set; }
        public string? Posid { get; set; }
        public string? Serialnumber { get; set; }
        public string? Imei { get; set; }
        public string? StatusPosCode { get; set; }
        public string? Locationname { get; set; }
        public bool? Isaffiliated { get; set; }
        public Guid? Locationcid { get; set; }
        public string? Description { get; set; }
        public Guid Agentid { get; set; }
        public DateTime Datecreation { get; set; }
        public string? DatecreationString { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string? Updateby { get; set; }
    }
}
