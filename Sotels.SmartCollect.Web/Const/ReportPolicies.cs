using Microsoft.AspNetCore.Authorization;

namespace Sotels.SmartCollect.Web.Const
{
    public static class ReportPolicies
    {
        public const string ModuleName = "backoffice.repport";
        public const string DashBoard = "repport_dashBoard";
        public const string ReportTransactions = "repport.transaction";
        public const string ReportLogs = "repport.logs";

        public static AuthorizationOptions SetReportPolicies(this AuthorizationOptions options)
        {
            options.AddPolicy(DashBoard, policy =>
            {
                policy.RequireClaim(ModuleName, "repport.dashBoard");
            });

            options.AddPolicy(ReportTransactions, policy =>
            {
                policy.RequireClaim(ModuleName, "repport.transaction");
            });

            options.AddPolicy(ReportLogs, policy =>
            {
                policy.RequireClaim(ModuleName, "repport.logs");
            });
        
            return options;
        }
    }
}
