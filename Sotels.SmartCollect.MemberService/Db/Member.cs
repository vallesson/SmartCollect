using System;
using System.Collections.Generic;
using System.Security.Principal;

namespace Sotels.SmartCollect.MemberService.Db
{
    public partial class Member
    {
        public Member()
        {
            Collectcycle = new HashSet<Collectcycle>();
        }
        
        public Guid Memberid { get; set; }
        public string Name { get; set; }
        public string Membercode { get; set; }
        public string Localisation { get; set; }
        public string Contactpersonlastname { get; set; }
        public string Contactpersonfirstname { get; set; }
        public string Gendercode { get; set; }
        public DateTime? Contactpersondob { get; set; }
        public string Nationnality { get; set; }
        public string Tel1 { get; set; }
        public string Tel2 { get; set; }
        public string Email { get; set; }
        public bool Isactive { get; set; }
        public bool Isaproved { get; set; }
        public string Photourl { get; set; }
        public DateTime Creationdate { get; set; }
        public string Createdby { get; set; }
        public DateTime Updatedate { get; set; }
        public string Updatedby { get; set; }
        public string Zonecode { get; set; }
        public byte[] Photo { get; set; }

        public byte[] IdentityDocument { get; set; }    
        public string IdentityDocumentName {  get; set; } 
        public string IdentityDocumentReference {  get; set; }

        public byte[] AdditionalIdentityDocument { get; set; }
        public string AdditionalIdentityDocumentName { get; set; }

        public bool Mustchangepass { get; set; }
        public string Ididentity { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public virtual Gender? GendercodeNavigation { get; set; }
        public virtual Country? NationnalityNavigation { get; set; }
        public virtual ICollection<Collectcycle> Collectcycle { get; set; }
    }
}
