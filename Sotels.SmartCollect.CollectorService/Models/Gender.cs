using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectorService.Models
{
    public class Gender
    {
        public Gender()
        {
            Collector = new HashSet<Collector>();
        }

        public string Gendercode { get; set; }
        public string Value { get; set; }

        public virtual ICollection<Collector> Collector { get; set; }
    }

    public class VallMd
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

    }
}
