namespace Sotels.SmartCollect.MemberService.Models
{
    public class MemberActivity
    {
        public Guid Memberid { get; set; }
        public Guid ActivityId { get; set; }
    }

    public class MemActivityMulti {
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
    }
}
