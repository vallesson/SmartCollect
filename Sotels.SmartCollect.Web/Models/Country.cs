using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.Web.Models
{
    public class Country
    {
        public string Countryisocode2 { get; set; }
        public string Countryisocode3 { get; set; }
        public string Name { get; set; }
        public string Currencycode { get; set; }
        public string Internetdomain { get; set; }
    }

    public class VallMd
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

    }
}
