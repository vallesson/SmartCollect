namespace Sotels.SmartCollect.CollectorService.Models.Tms
{
    public class PoshistoryMd
    {
        public Guid Poshistoryid { get; set; }
        public string Posid { get; set; }
        public string Serialnumber { get; set; }
        public string Username { get; set; }
        public string Action { get; set; }
        public List<string> PosCodeList { get; set; }
        public List<string> SerialNumberList { get; set; }
        public DateTime Dateaction { get; set; }
        public string DateactionString { get; set; }
        public string Description { get; set; }
    }
}
