using System.ComponentModel.DataAnnotations;

namespace Sotels.SmartCollect.MemberService.Models
{
    public class Zone
    {
        public string Zonecode { get; set; }
        [Required(ErrorMessage = "Nom est obligatoire")]
        public string Name { get; set; }
        public string? StatusString { get; set; }
        public string? CollectorName { get; set; }
        public Guid? Agencyid { get; set; }
    }
}
