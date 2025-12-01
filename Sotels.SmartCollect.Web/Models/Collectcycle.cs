using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.Web.Models
{
    public class Collectcycle
    {
        public Guid Collectcycleid { get; set; }
        public Guid Memberid { get; set; }
        public decimal? Stake { get; set; }
        public decimal? Negociatedcomission { get; set; }
        public DateTime Cyclesubscriptiondate { get; set; }
        public int Cycledaycount { get; set; }
         
        public bool Isclosed { get; set; }
        public string Type { get; set; }
        public string Statut { get; set; }
        public string MemberName { get; set; }
        public string Name { get; set; }
        public string CyclesubscriptiondateString { get; set; }
        public virtual Member Member { get; set; }
    }
}
