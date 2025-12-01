namespace Sotels.SmartCollect.CollectorService.Db
{
    public partial class Pos
    {
        public string Posid { get; set; }
        public string Serialnumber { get; set; }
        public string Imei { get; set; }
        public string StatusPosCode { get; set; }
        public bool? Isaffiliated { get; set; }
        public DateTime Datecreation { get; set; }
        public string Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string Updateby { get; set; }
        public Guid? Locationid { get; set; }
        public string Description { get; set; }
        public virtual StatusPos StatusPosCodeNavigation { get; set; }
    }
}
