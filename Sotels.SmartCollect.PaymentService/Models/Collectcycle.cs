namespace Sotels.SmartCollect.PaymentService.Models
{
    public class Collectcycle
    {
        public Guid Collectcycleid { get; set; }
        public Guid Memberid { get; set; }
        public decimal? Stake { get; set; }
        public Guid ActivityId { get; set; }
        public decimal? Negociatedcomission { get; set; }
        public DateTime Cyclesubscriptiondate { get; set; }
        public int? CycledayPaidcount { get; set; }
        public DateTime EventDate { get; set; }
        public string Name { get; set; }
        public bool IsTontine { get; set; }
        public int Cycledaycount { get; set; }
        public bool Isclosed { get; set; }
        public string Type { get; set; }
        public string Statut { get; set; }
        public string MemberName { get; set; }
        public string CyclesubscriptiondateString { get; set; }
    }

    public class Activity
    {
        public Guid ActivityId { get; set; }
        public string Name { get; set; }
        public bool IsPeriodic { get; set; }
        public decimal Amount { get; set; }
        public bool Isactive { get; set; }
        public string? StartDateString { get; set; }
        public string? AmountString { get; set; }
        public int MemberCount { get; set; }
        public string? Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? EndDateString { get; set; }
        public int Periode { get; set; }
        public bool IsTontine { get; set; }
        public int PaymentCount { get; set; }
        public string CreateBy { get; set; }
        public string UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string? Statut { get; set; }
        public byte[]? Photo { get; set; }
        public string? Photourl { get; set; }
    }
}
