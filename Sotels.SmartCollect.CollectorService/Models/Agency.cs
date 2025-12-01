using Sotels.SmartCollect.CollectorService.Db;
using System.ComponentModel.DataAnnotations;

namespace Sotels.SmartCollect.CollectorService.Models
{
    public  class CollectorposMulti
    {
        public Guid Collectorid { get; set; }
        public Guid Agencyid { get; set; }
        public string CollectorName { get; set; }
        public string Createdby { get; set; }
        public List<Collectorpos> collectorpos { get; set; }
    }
    public class Agency
    {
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
    public partial class AgencyposMd
    {
        public string? Posid { get; set; }
        public DateTime? Datecreation { get; set; }
        public Guid? Locationid { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string? Updateby { get; set; }
        public Guid? Agencyid { get; set; }
        public string? AgencyName { get; set; }
        public string? AgentName { get; set; }
    }
    public  class ZoneposMulti
    {
        public Guid? Agencyid { get; set; }
        public string? ZoneCode { get; set; }
        public string? ZoneName { get; set; }
        public string? Createdby { get; set; }
        public List<Zonepos> Zonepos { get; set; }
        public List<Zone> Zones { get; set; }
    }
    public partial class AgencyposMulti
    {
        public Guid? Agencyid { get; set; }
        public string? Createdby { get; set; }
        public string? AgencyName { get; set; }
        public List<AgencyposMd> Agencypos { get; set; }
        public List<Agency> Agencies { get; set; }
    }
}
