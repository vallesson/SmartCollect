using System;
using System.Collections.Generic;

namespace Sotels.SmartCollect.Web.Db
{
    public partial class Gender
    {
        public Gender()
        {
            Collector = new HashSet<Collector>();
        }

        public string Gendercode { get; set; } = null!;
        public string Value { get; set; } = null!;

        public virtual ICollection<Collector> Collector { get; set; }
    }
}
