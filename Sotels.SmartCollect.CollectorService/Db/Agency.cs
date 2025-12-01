namespace Sotels.SmartCollect.CollectorService.Db
{
    public partial class Agency
    {
        public Agency()
        {
            Zone = new HashSet<Zone>();
            Collector = new HashSet<Collector>();
        }
        public string Name { get; set; }
        public Guid Agencyid { get; set; }
        public Guid Locationid { get; set; }
        public DateTime? Datecreation { get; set; }
        public string Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string Updateby { get; set; }
        public virtual Location Location { get; set; }
        public virtual ICollection<Zone> Zone { get; set; }
        public virtual ICollection<Collector> Collector { get; set; }

    }
}
