namespace Sotels.SmartCollect.CollectService.Models
{
    public class CollectCycleMember
    {
        public Guid Memberid { get; set; }
        public Guid ActivityId { get; set; }
        public Guid Collectcycleid { get; set; }
        public bool Isclosed { get; set; }
        public decimal Stake { get; set; }
        public int Cycledaycount { get; set; }
        public decimal Negociatedcomission { get; set; }
    }
}
