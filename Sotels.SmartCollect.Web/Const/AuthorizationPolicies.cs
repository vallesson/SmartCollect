namespace Sotels.SmartCollect.Web.Const
{
    public static class AuthorizationPolicies
    {
        public static IServiceCollection SetBackOfficePolicies(IServiceCollection services)
        {
            services.AddAuthorization(opts => {

                //Backoffice permissions
                opts
                .SetCollectorPolicies()
                .SetMemberPolicies()
                .SetSettingPolicies()
                .SetReportPolicies()
                .SetComptabPolicies()
                ;
            });

            return services;
        }
        public class BuitinRoles
        {
            public const string Administrator = "#Administrators";
        }
    }
}
