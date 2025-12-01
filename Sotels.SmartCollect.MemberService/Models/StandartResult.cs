namespace Sotels.SmartCollect.MemberService.Models
{
    public class StandartResult
    {
        public string? TempPassword { get; set; }
        public string? UserId { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string? NewPassword { get; set; }
        public bool MustChangePassword { get; set; }
    }
}
