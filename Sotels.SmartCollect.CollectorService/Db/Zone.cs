using System;
using System.Collections.Generic;

namespace Sotels.SmartCollect.CollectorService.Db
{
    public partial class Zone
    {
        

        public string Zonecode { get; set; }
        public Guid Agencyid { get; set; }
        public string Name { get; set; }
        public bool? Isaffiliated { get; set; }
        public virtual Agency Agency { get; set; }
    }
}
