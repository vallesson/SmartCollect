using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.MemberService.Models
{
    public class CollectCycleMember
    {
        public Guid Memberid { get; set; }
        public Guid ActivityId { get; set; }
        public Guid Collectcycleid { get; set; }
        public bool Isclosed { get; set; }
        public bool IsTontine { get; set; }
        public decimal Stake { get; set; }
        public string Name { get; set; }
        public int Cycledaycount { get; set; }
        public decimal Negociatedcomission { get; set; } 
    }
    public class Activity
    {
        public Guid ActivityId { get; set; }
        public string Name { get; set; }
        public bool IsPeriodic { get; set; }
        public decimal Amount { get; set; }
        public string StartDateString { get; set; }
        public string AmountString { get; set; }
        public int MemberCount { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string EndDateString { get; set; }
        public int Periode { get; set; }
        public bool IsTontine { get; set; }
        public int PaymentCount { get; set; }
        public string CreateBy { get; set; }
        public string UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
