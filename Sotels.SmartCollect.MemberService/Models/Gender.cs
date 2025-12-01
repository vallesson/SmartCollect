using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.MemberService.Models
{
    public class Gender
    {
        public Gender()
        {
            Member = new HashSet<Member>();
        }

        public string Gendercode { get; set; }
        public string Value { get; set; }

        public virtual ICollection<Member> Member { get; set; }
    }

}
