namespace Sotels.SmartCollect.CollectorService.Db
{
    public partial class Poshistory
    {
        public Guid Poshistoryid { get; set; }
        public string Serialnumber { get; set; }
        public string Username { get; set; }
        public string Action { get; set; }
        public DateTime Dateaction { get; set; }
        public string Description { get; set; }
    }
}
