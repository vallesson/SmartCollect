using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectorService.Models
{
    public class CollectorMultiple
    {
        public List<Collector> Collectors { get; set; }
    }
    public class Collector
    {
        public Guid Collectorid { get; set; }
        public string Name { get; set; }
        public string Collectorcode { get; set; }
        public string Contactpersonlastname { get; set; }
        public string Ididentity { get; set; }
        public string AgencyName { get; set; }
        public decimal Amount { get; set; }
        public string Login { get; set; }
        public Guid Agencyid { get; set; }
        public Guid Locationid { get; set; }
        public string Password { get; set; }
        public string Localisation { get; set; }
        public string Contactpersonfirstname { get; set; }
        public string Gendercode { get; set; }
        public DateTime? Contactpersondob { get; set; }
        public string Nationnality { get; set; }
        public string Tel1 { get; set; }
        public string Tel2 { get; set; }
        public string Email { get; set; }
        public string? FullName { get; set; }
        public decimal RateCommission { get; set; }
        public bool CommissioIsfix { get; set; }
        public decimal CommissionAmount { get; set; }
        public bool Isactive { get; set; }
        public string Statut { get; set; }
        public bool Mustchangepass { get; set; }
        public string? Photourl { get; set; }
        public DateTime Creationdate { get; set; }
        public string? Createdby { get; set; }
        public DateTime Updatedate { get; set; }
        public string? Updatedby { get; set; }
        public decimal? Maxallowedamountperday { get; set; }
        public List<Zone>? Zones { get; set; }

    }

    public class LoginCollectorMd
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string SerialNumber { get; set; }
    }
}
