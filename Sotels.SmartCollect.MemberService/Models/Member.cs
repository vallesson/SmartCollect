using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.MemberService.Models
{
    public class MembersMultiple
    {
        public List<Member> Members { get; set; }
    }
    public class Member
    {

        public string? ZoneName { get; set; }
        public Guid Memberid { get; set; }
        public bool Isaproved { get; set; }
        public string? FullName { get; set; }
        public string? Name { get; set; }
        public string? Membercode { get; set; }
        [Required(ErrorMessage = "Chois du canal (tpe, web) est obligatoire")]
        public string ChannelCode { get; set; }
        public string? Statut { get; set; }
        
        public string Contactpersonlastname { get; set; }
        
        public string Contactpersonfirstname { get; set; }
        
        public string Gendercode { get; set; }
        public bool Mustchangepass { get; set; }
        public string? Ididentity { get; set; }
        [Required(ErrorMessage = "Nom d'utilisateur est obligatoire")]
        public string Login { get; set; }
        public string? Password { get; set; }

        public DateTime? Contactpersondob { get; set; }
       
        public string? Nationnality { get; set; }
      
        public string Tel1 { get; set; }
        public string? Tel2 { get; set; }
        public string Email { get; set; }
        public bool Isactive { get; set; }
        public string? Photourl { get; set; }
        public DateTime? Creationdate { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Updatedate { get; set; }
        public string? Updatedby { get; set; }
        
        public string Zonecode { get; set; }
        public byte[]? Photo { get; set; }
        public byte[]? IdentityDocument { get; set; }
        public string? IdentityDocumentName { get; set; }
        
        public string? IdentityDocumentReference { get; set; }

        public byte[]? AdditionalIdentityDocument { get; set; }
        public string? AdditionalIdentityDocumentName { get; set; }
        public virtual Gender? GendercodeNavigation { get; set; }
        public virtual Country? NationnalityNavigation { get; set; }
        public List<Collectcycle>? Collectcycle { get; set; }

    }

}
