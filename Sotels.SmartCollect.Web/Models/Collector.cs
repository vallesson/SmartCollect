using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.Web.Models
{
    public class CollectorMultiple
    {
        public List<Collector> Collectors { get; set; } 
    }
    public class FileCollectorImage
    {
        public IFormFile file { get; set; }
        public string collector { get; set; }
    }
    public class Collector
    {
        public string AgencyName {  get; set; } 
        public string? FullName { get; set; }  
        public Guid Collectorid { get; set; }
        
        public string Name { get; set; }
        public string Collectorcode { get; set; }
        
        public string Contactpersonlastname { get; set; }
        
        public string Contactpersonfirstname { get; set; }

        
        public string Gendercode { get; set; }
        
        public Guid Agencyid { get; set; }
        public Guid Locationid { get; set; }

        public string Localisation { get; set; }
        public DateTime? Contactpersondob { get; set; }

       
        public string Nationnality { get; set; }

       
        public string Tel1 { get; set; }

        public string? Tel2 { get; set; }

        public string? Email { get; set; }
       
        public bool Isactive { get; set; }

        [Display(Name = "Changer mot de passe: ")]
        public bool Mustchangepass { get; set; }

        [Display(Name = "Montant maximal: ")]
        public decimal? Maxallowedamountperday { get; set; }

        public string Ididentity { get; set; }
       
        public string Login { get; set; }

        public string Password { get; set; }
        public string Statut { get; set; }
       
        public decimal RateCommission { get; set; }
       
        public bool CommissioIsfix { get; set; }
      
        public decimal CommissionAmount { get; set; }
        public Guid? AgencyidUserCurrent { get; set; }
        public Guid? LocationidUserCurrent { get; set; }
        public string? ZonecodeUserCurrent { get; set; }
        public List<Zone> Zones { get; set; }
    }
    public class UploadCollectorFiles
    {
        public IFormFile File { get; set; }
        public string CollectorList { get; set; }
    }

   
}
