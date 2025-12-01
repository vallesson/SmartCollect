namespace Sotels.SmartCollect.Web.Models.Tms
{
    public class Collectorpos
    {
        public Guid Collectorid { get; set; }
        public string Posid { get; set; }
        public DateTime? Datecreation { get; set; }
        public string Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string Updateby { get; set; }
        public string Zonecode { get; set; }
        public string Serialnumber { get; set; }
        public Guid Agencyid { get; set; }
    }

    public class DeleteCollectorPosRequest
    {
        public List<LocationTpeToUpload> Tpetodelete { get; set; }
        public string Collectname { get; set; }
        public Guid Collectorid { get; set; }
        public Guid LocationId { get; set; }
        public string LocationName { get; set; }    
    }
}
