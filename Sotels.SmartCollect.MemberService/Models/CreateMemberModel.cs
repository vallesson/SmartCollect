using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.MemberService.Models
{
    public class CreateMemberModel
    {
        public Guid Memberid { get; set; }
        public string Name { get; set; }
        public string Membercode { get; set; }
        public string Contactpersonlastname { get; set; }
        public string Contactpersonfirstname { get; set; }
        public string Gendercode { get; set; }
        public DateTime? Contactpersondob { get; set; }
        public string Nationnality { get; set; }
        public string Tel1 { get; set; }
        public string Tel2 { get; set; }
        public string Email { get; set; } 
        public bool Isactive { get; set; }
        public string Photourl { get; set; }
        public DateTime Creationdate { get; set; }
        public string Createdby { get; set; }
        public DateTime Updatedate { get; set; }
        public string Updatedby { get; set; }
        public string Zonecode { get; set; }

        public Guid Collectcycleid { get; set; }
        public decimal Stake { get; set; }
        public decimal Negociatedcomission { get; set; }
        public DateTime Cyclesubscriptiondate { get; set; }
        public int Cycledaycount { get; set; }
        public bool Isclosed { get; set; }
    }
}
