using System;
using System.Collections.Generic;

namespace Sotels.SmartCollect.Web.Db
{
    public partial class Zone
    {
        public string Zonecode { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool? Isaffiliated { get; set; }
    }
}
