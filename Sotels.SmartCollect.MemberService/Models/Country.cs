using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.MemberService.Models
{
    public class Country
    {
        public Country()
        {
            Member = new HashSet<Member>();
        }

        public string Countryisocode2 { get; set; }
        public string Countryisocode3 { get; set; }
        public string Name { get; set; }
        public string Currencycode { get; set; }
        public string Internetdomain { get; set; }

        public virtual ICollection<Member> Member { get; set; }
    }

}
