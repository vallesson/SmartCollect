using System.ComponentModel.DataAnnotations;

namespace Sotels.SmartCollect.Web.Models.Collects
{
    public class FileActivityImage
    {
        public IFormFile file { get; set; }
        public string activity { get; set; }
    }
    public class Activity
    {
        public Guid ActivityId { get; set; }
        
        public int ReversalNumber { get; set; } 
        public string? Name { get; set; }
        public bool Isactive { get; set; }
        public string Statut { get; set; }
        public bool IsPeriodic { get; set; }
        
        public decimal Amount { get; set; }
        public string AmountString { get; set; }
        public int MemberCount { get; set; }
        public string? Description { get; set; }
       
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "Date de début est obligatoire")]
        public string? StartDateString { get; set; }
       
        public DateTime EndDate { get; set; }
        [Required(ErrorMessage = "Date de fin est obligatoire")]
        public string? EndDateString { get; set; }
        public bool IsTontine { get; set; }
        [Required(ErrorMessage = "Périod est obligatoire")]
        public int Periode { get; set; }
        public int PaymentCount { get; set; }
        public string CreateBy { get; set; }
        public string UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public byte[]? Photo { get; set; }
        public string? Photourl { get; set; }
    }
}
