namespace Sotels.SmartCollect.PaymentService.Db
{
	public partial class ReversalRequest
	{
		public ReversalRequest()
		{
			Transaction = new HashSet<Transaction>();
		}

		public Guid ReversalId { get; set; }			
		public string Msisdn { get; set; }
		public DateTime CreateDate { get; set; }
		public string Createby { get; set; }
		public string? Description { get; set; }
		public DateTime? UpdateDate { get; set; }
		public string? Updateby { get; set; }
		public decimal Amount { get; set; }
		public string ReversalStatus { get; set; }
		public Guid Memberid { get; set; }
		public Guid ActivityId { get; set; }
		public string Checksum { get; set; }
		public string? Approbator { get; set; }
		public DateTime? Approvaldate { get; set; }
		public DateTime? PaymentDate { get; set; }
		public bool? Reversed { get; set; }
		public bool? IsMobileMoney { get; set; }
		public int? ReversalMethod { get; set; }
		public string? Documentname { get; set; }
		public string? PaidBy { get; set; }
		public byte[]? Documentcontent { get; set; }

		public virtual ICollection<Transaction> Transaction { get; set; }
	}
}
