namespace Sotels.SmartCollect.CollectorService.Models
{
    public class Logs
    {
        public DateTime Datecreation { get; set; }
        public string DatecreationString { get; set; }
        public string ProfilName { get; set; }
        public string Action { get; set; }
        public string UserName { get; set; }
        public string Description { get; set; }
        public Guid LogId { get; set; }
        public string Updateby { get; set; }
    }
}
