namespace Sotels.SmartCollect.CollectorService.Db
{
    public partial class Location
    {
        public Location()
        {
            Agency = new HashSet<Agency>();
        }
        public int Parentid { get; set; }
        
        public string Name { get; set; }
        public Guid Locationid { get; set; }
        public DateTime? Datecreation { get; set; }
        public string Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string Updateby { get; set; }

        public virtual ICollection<Agency> Agency { get; set; }
    }
}
