using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectService.Models
{
    public class Collect
    {
        public Guid Collectid { get; set; }
        public Guid Memberid { get; set; }
        public Guid Collectorid { get; set; }
        public DateTime? Syncdate { get; set; }
        public string? Syncedby { get; set; }
        public int Cycledaycount { get; set; }
        public DateTime? Collectdate { get; set; }
        public Guid Collectcycleid { get; set; }
        public decimal Collectedamount { get; set; }   
    }
    public class Collectcycle
    {
        public Guid Collectcycleid { get; set; }
        public Guid Memberid { get; set; }
        public decimal? Stake { get; set; }
        public decimal? Negociatedcomission { get; set; }
        public DateTime Cyclesubscriptiondate { get; set; }
        public string Name { get; set; }
        public bool IsTontine { get; set; }
        public Guid ActivityId { get; set; }
        public int? CycledayPaidcount { get; set; }
        public int Cycledaycount { get; set; }
        public bool Isclosed { get; set; }
       
    }
}
