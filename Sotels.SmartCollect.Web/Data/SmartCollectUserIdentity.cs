using Microsoft.AspNetCore.Identity;

namespace Sotels.SmartCollect.Web.Data
{
    public enum AccountType
    {
        Undefined,
        Employee,
        Collector,
        Member
    }
    public class SmartCollectUserIdentity : IdentityUser
    {
        public string? TempPassword { get; set; }
        public bool MustChangePassword { get; set; }
        public AccountType Type { get; set; }
        public DateTime LastPasswordChangedDate { get; set; }
        public string? SecretKey { get; set; }
    }
}
