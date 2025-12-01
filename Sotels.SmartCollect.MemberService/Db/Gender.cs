using System;
using System.Collections.Generic;

namespace Sotels.SmartCollect.MemberService.Db
{
    public partial class Gender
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
