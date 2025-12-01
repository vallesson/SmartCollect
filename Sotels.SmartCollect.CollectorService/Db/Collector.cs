using System;
using System.Collections.Generic;

namespace Sotels.SmartCollect.CollectorService.Db
{
    public partial class Collector
    {
        public Guid Collectorid { get; set; }
        public string Name { get; set; }
        public string Collectorcode { get; set; }
        public Guid Agencyid { get; set; }
        public string Contactpersonlastname { get; set; }
        public string Contactpersonfirstname { get; set; }
        public string Gendercode { get; set; }
        public string Localisation { get; set; }
        public DateTime? Contactpersondob { get; set; }
        public string Nationnality { get; set; }
        public string Tel1 { get; set; }
        public string Tel2 { get; set; }
        public string Email { get; set; }
        public bool Isactive { get; set; }
        public bool Mustchangepass { get; set; }
        public string Photourl { get; set; }
        public DateTime Creationdate { get; set; }
        public string Createdby { get; set; }
        public DateTime Updatedate { get; set; }
        public string Updatedby { get; set; }
        public decimal? Maxallowedamountperday { get; set; }
        public string Ididentity { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public decimal RateCommission { get; set; }
        public decimal CollectorCommission { get; set; }
        public bool CommissioIsfix { get; set; }
        public decimal CommissionAmount { get; set; }
        public virtual Gender GendercodeNavigation { get; set; }
        public virtual Country NationnalityNavigation { get; set; }
        public virtual Agency Agency { get; set; }

    }
}
