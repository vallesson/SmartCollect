namespace Sotels.SmartCollect.Web.Models.UserProfiles
{
    public class AccountCreationResult
    {
        public bool IsSuccess { get; set; }
        public string UserId { get; set; }
        public string ResultCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
