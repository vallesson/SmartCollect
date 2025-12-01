using Sotels.SmartCollect.Web.Models.Tms;
using System.ComponentModel.DataAnnotations;

namespace Sotels.SmartCollect.Web.Models
{
    public  class CollectorposMulti
    {
        public Guid Collectorid { get; set; }
        public Guid Agencyid { get; set; }
        public string CollectorName { get; set; }
        public string Createdby { get; set; }
        public List<Collectorpos> collectorpos  { get; set; }
    }
    public  class ZoneposMulti
    {
        public Guid Agencyid { get; set; }
        public string ZoneCode { get; set; }
        public string ZoneName { get; set; }
        public string Createdby { get; set; }
        public List<Zonepos> Zonepos { get; set; }
        public List<Zone> Zones { get; set; }
    }
    public  class AgencyposMulti
    {
        public Guid Agencyid { get; set; }
        public string AgencyName { get; set; }
        public string Createdby { get; set; }
        public List<Agencypos> Agencypos { get; set; }
        public List<Agency> Agencies { get; set; }
    }
    public  class Agencypos
    {
        public string Posid { get; set; }
        public DateTime? Datecreation { get; set; }
        public string Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string Updateby { get; set; }
        public Guid Locationid { get; set; }
        public Guid Agencyid { get; set; }
    }
    public class LocationposMd
    {
        public string Posid { get; set; }
        public string Locationcode { get; set; }
        public string CreateBy { get; set; }
        public Guid Locationcid { get; set; }
    }
    public class LocationposMulti
    {
        public Guid Locationcid { get; set; }
        public string CreateBy { get; set; }
        public List<LocationposMd> Locationpos { get; set; }
        public List<LocationMd>? Locations { get; set; }
    }

    public class Siege
    {
        [Required(ErrorMessage = "Nom est obligatoire")]
        public string Name { get; set; }
        public Guid Locationid { get; set; }
        public DateTime? Datecreation { get; set; }
        public string Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string Updateby { get; set; }
        public int Parentid { get; set; }

    }

    public class LocationMd
    {
        [Required(ErrorMessage = "Nom est obligatoire")]
        public string Name { get; set; }
        public Guid Locationid { get; set; }
        public DateTime? Datecreation { get; set; }
        public string Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string Updateby { get; set; }
        public int Parentid { get; set; }

    }
    public class FileSetting
    {
        public IFormFile file { get; set; }
        public string Locations { get; set; }
        public string Agencies { get; set; }
        public string Zones { get; set; }
    }
    public class Agency
    {
        
        [Required(ErrorMessage = "Nom est obligatoire")]
        public string Name { get; set; }
        public string LocationName { get; set; }    
        public Guid Agencyid { get; set; }
        [Required(ErrorMessage = " Siège est obligatoire")]
        public Guid Locationid { get; set; }
        public DateTime? Datecreation { get; set; }
        public string Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string Updateby { get; set; }
    }



    public class Zone
    {
        public string Zonecode { get; set; }
        //[Required(ErrorMessage = "Nom est obligatoire")]
        public string Name { get; set; }
        public Guid Agencyid { get; set; }
        public string StatusString { get; set; }
        public string CollectorName { get; set; }
        public string AgencyName { get; set; }  
    }
}
