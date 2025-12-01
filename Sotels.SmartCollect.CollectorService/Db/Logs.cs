namespace Sotels.SmartCollect.CollectorService.Db
{
    public partial class Logs
    {
        public Guid LogId { get; set; }
        public string ProfilName { get; set; }
        public DateTime Datecreation { get; set; }        
        public string Action { get; set; }
        public string UserName { get; set; }
        public string Description { get; set; }
      
    }
}
