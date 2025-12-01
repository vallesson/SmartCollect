using Microsoft.AspNetCore.Authorization;
using Microsoft.CodeAnalysis.Differencing;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Sotels.SmartCollect.Web.Const
{
    public static class SettingPolicies
    {
        public const string ModuleName = "backoffice.setting";
        //public const string UserManage = "setting_users_manage";
        public const string CreateUser = "setting.users.create";
        public const string EditUser = "setting.users.edit";
        public const string UserPasswordReset = "setting_users_passwordReset";
        public const string DisableUser = "setting_users_DisableUser";
        public const string MasterData = "setting_data";
        public const string TmsManage = "setting_tms_manage";
        public const string ProfilManage = "setting_profile_manage";

        public static AuthorizationOptions SetSettingPolicies(this AuthorizationOptions options)
        {
            //options.AddPolicy(UserManage, policy =>
            //{
            //    policy.RequireClaim(ModuleName, "setting.users.manage");
            //});

            options.AddPolicy(UserPasswordReset, policy =>
            {
                policy.RequireClaim(ModuleName, "setting.users.passwordReset");
            });
            
            options.AddPolicy(CreateUser, policy =>
            {
                policy.RequireClaim(ModuleName, "setting.users.create");
            });

            options.AddPolicy(EditUser, policy =>
            {
                policy.RequireClaim(ModuleName, "setting.users.edit");
            });

            options.AddPolicy(DisableUser, policy =>
            {
                policy.RequireClaim(ModuleName, "setting.users.DisableUser");
            });
            options.AddPolicy(MasterData, policy =>
            {
                policy.RequireClaim(ModuleName, "setting.data");
            });
            options.AddPolicy(TmsManage, policy =>
            {
                policy.RequireClaim(ModuleName, "setting.tms.manage");
            });
            options.AddPolicy(ProfilManage, policy =>
            {
                policy.RequireClaim(ModuleName, "setting.profile.manage");
            });
          

            return options;
        }
    }
}
