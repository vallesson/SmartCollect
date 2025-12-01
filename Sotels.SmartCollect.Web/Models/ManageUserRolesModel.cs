namespace Sotels.SmartCollect.Web.Models
{
    public class ManageUserRolesModel
    {
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public bool Selected { get; set; }
    }
    public class AccountResetModelResult
    {
        public bool IsReset { get; set; }
        public string NewPassword { get; set; }
        public string ResultCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
