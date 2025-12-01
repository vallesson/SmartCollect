namespace Sotels.SmartCollect.CollectorService.Db
{
    public partial class Collectorpos
    {
        public Guid Collectorid { get; set; }
        public string Posid { get; set; }
        public DateTime? Datecreation { get; set; }
        public string Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string Updateby { get; set; }
        public string Zonecode { get; set; }
        public string Serialnumber { get; set; }
        public Guid Agencyid { get; set; }
    }
}
