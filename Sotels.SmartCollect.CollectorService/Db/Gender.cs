using System;
using System.Collections.Generic;

namespace Sotels.SmartCollect.CollectorService.Db
{
    public partial class Gender
    {
        public Gender()
        {
            Collector = new HashSet<Collector>();
        }

        public string Gendercode { get; set; }
        public string Value { get; set; }

        public virtual ICollection<Collector> Collector { get; set; }
    }
}
