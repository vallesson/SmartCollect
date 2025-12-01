using System;
using System.Collections.Generic;

namespace Sotels.SmartCollect.MemberService.Db
{
    public partial class Collectcycle
    {
        public Guid Collectcycleid { get; set; }
        public Guid Memberid { get; set; }
        public Guid ActivityId { get; set; }
        public decimal? Stake { get; set; }
        public decimal? Negociatedcomission { get; set; }
        public DateTime Cyclesubscriptiondate { get; set; }
        public int Cycledaycount { get; set; }
        public bool Isclosed { get; set; }
        public string Name { get; set; }
        public bool IsTontine { get; set; }
        public DateTime EventDate { get; set; }
        public virtual Member Member { get; set; } 
    }
}
