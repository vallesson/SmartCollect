using System.ComponentModel.DataAnnotations;

namespace Sotels.SmartCollect.Web.Models.Tms
{
    public class MultiPos
    {
        public List<PosMd> Pos { get; set; }
        public string Createdby { get; set; }
    }
    public class PosMd
    {
        public string? Action { get; set; }
        public string? Posid { get; set; }
        [Display(Name = "Numéro de série*: ")]
        [Required(ErrorMessage = " Numéro de série est obligatoire")]
        public string Serialnumber { get; set; }
        [Display(Name = "IMEI: ")]
        public string? Imei { get; set; }
        [Display(Name = "Statut*: ")]
        [Required(ErrorMessage = " Champ requis")]
        public string? StatusPosCode { get; set; }
        public string? Locationname { get; set; }
        public bool? Isaffiliated { get; set; }
        public Guid? Locationcid { get; set; }
        [Display(Name = "Commentaire: ")]
        public string? Description { get; set; }
        public Guid Agentid { get; set; }
        public DateTime Datecreation { get; set; }
        public string? DatecreationString { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Dateupdate { get; set; }
        public string? Updateby { get; set; }
        public string? CodeForStatus { get; set; }
        public string? LocationLabel { get; set; }
    }
}
