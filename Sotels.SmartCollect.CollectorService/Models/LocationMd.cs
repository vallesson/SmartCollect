namespace Sotels.SmartCollect.CollectorService.Models
{
    public class LocationposMulti
    {
        public Guid Locationcid { get; set; }
        public string? CreateBy { get; set; }
        public string? Description { get; set; }
        public List<LocationposMd> Locationpos { get; set; }
        public List<LocationMd>?  Locations { get; set; }
    }
  
    public class LocationMd
    {
        public string Name { get; set; }
        public int Parentid { get; set; }
        public Guid Locationid { get; set; }
        public DateTime? Datecreation { get; set; }
        public string Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string Updateby { get; set; }
    }
    public partial class LocationposMd
    {
        public string Posid { get; set; }
        public DateTime? Datecreation { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string? Updateby { get; set; }
        public string? Serialnumber { get; set; }
        public Guid Locationid { get; set; }
        public string? LocationName { get; set; }    
    }
}
