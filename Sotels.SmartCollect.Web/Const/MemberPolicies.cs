using Microsoft.AspNetCore.Authorization;

namespace Sotels.SmartCollect.Web.Const
{
    public static class MemberPolicies
    {
        public const string ModuleName = "backoffice.member";
        public const string DISABLE = "member_disable";
        public const string ENABLE = "member_enable";
        public const string APPROVE = "member_approve";
        public const string CREATE = "member_create";
        public const string EDIT = "member_edit";
        public const string RESET_PASSWORD = "member_resetpassword";


        public static AuthorizationOptions SetMemberPolicies(this AuthorizationOptions options)
        {
            options.AddPolicy(DISABLE, policy =>
            {
                policy.RequireClaim(ModuleName, "member.disable");
            });

            options.AddPolicy(ENABLE, policy =>
            {
                policy.RequireClaim(ModuleName, "member.enable");
            });

            options.AddPolicy(APPROVE, policy =>
            {
                policy.RequireClaim(ModuleName, "member.approve");
            });
            options.AddPolicy(CREATE, policy =>
            {
                policy.RequireClaim(ModuleName, "member.create");
            });
            options.AddPolicy(EDIT, policy =>
            {
                policy.RequireClaim(ModuleName, "member.edit");
            });
            options.AddPolicy(RESET_PASSWORD, policy =>
            {
                policy.RequireClaim(ModuleName, "member.resetpassword");
            });

            return options;
        }
    }
}
