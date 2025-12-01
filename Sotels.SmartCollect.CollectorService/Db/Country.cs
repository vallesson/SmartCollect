using System;
using System.Collections.Generic;

namespace Sotels.SmartCollect.CollectorService.Db
{
    public partial class Country
    {
        public Country()
        {
            Collector = new HashSet<Collector>();
        }

        public string Countryisocode2 { get; set; }
        public string Countryisocode3 { get; set; }
        public string Name { get; set; }
        public string Currencycode { get; set; }
        public string Internetdomain { get; set; }

        public virtual Currency CurrencyCodeNavigation { get; set; }
        public virtual ICollection<Collector> Collector { get; set; }
    }
}
