using System.ComponentModel.DataAnnotations;

namespace Sotels.SmartCollect.PaymentService.Models
{
    public class Member
    {
        public Guid Memberid { get; set; }
        public string Zonecode { get; set; }
        public string? Name { get; set; }
        public string Login { get; set; }
        public string? Contactpersonlastname { get; set; }
        public string? Contactpersonfirstname { get; set; }
        public List<Collectcycle>? Collectcycle { get; set; }
    }
    public class CreateMemberModelResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public Member? Member { get; set; }
        public IEnumerable<Member>? GetMembers { get; set; }
    }
    public class MemberOfZones
    {
        public List<Zone> Zones { get; set; }
        public bool IsTontine { get; set; }
    }
}
