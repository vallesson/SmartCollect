using Microsoft.AspNetCore.Authorization;

namespace Sotels.SmartCollect.Web.Const
{
    public static class CollectorPolicies
    {
        public const string ModuleName = "backoffice.collector";
        public const string DISABLE = "collector_disable";
        public const string ENABLE = "collector_enable";
        public const string APPROVE = "collector_approve";
        public const string CREATE = "collector_create";
        public const string EDIT = "collector_edit";
        public const string RESET_PASSWORD = "collector_resetpassword";
      
        public static List<string> GetListPolicies()
        {
            List<string> myListe = new()
            {
                DISABLE, ENABLE, APPROVE, CREATE, EDIT, RESET_PASSWORD
            };
            return myListe;
        }
        public static AuthorizationOptions SetCollectorPolicies(this AuthorizationOptions options)
        {
            options.AddPolicy(DISABLE, policy =>
            {
                policy.RequireClaim(ModuleName, "collector.disable");
            });

            options.AddPolicy(ENABLE, policy =>
            {
                policy.RequireClaim(ModuleName, "collector.enable");
            });

            options.AddPolicy(APPROVE, policy =>
            {
                policy.RequireClaim(ModuleName, "collector.approve");
            });
            options.AddPolicy(CREATE, policy =>
            {
                policy.RequireClaim(ModuleName, "collector.create");
            });
            options.AddPolicy(EDIT, policy =>
            {
                policy.RequireClaim(ModuleName, "collector.edit");
            });
            options.AddPolicy(RESET_PASSWORD, policy =>
            {
                policy.RequireClaim(ModuleName, "collector.resetpassword");
            });

            return options;
        }

    }
}
