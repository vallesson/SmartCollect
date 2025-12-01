using System;
using System.Collections.Generic;

namespace Sotels.SmartCollect.CollectService.Db
{
    public partial class Collect
    {
        public Guid Collectid { get; set; }
        public Guid Memberid { get; set; }
        public Guid Collectorid { get; set; }
       
        public DateTime Syncdate { get; set; }
        public string Syncedby { get; set; }
        public DateTime Collectdate { get; set; }
        public Guid Collectcycleid { get; set; }
        public decimal Collectedamount { get; set; }
    }
}
