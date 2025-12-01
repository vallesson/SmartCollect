using Microsoft.AspNetCore.Authorization;

namespace Sotels.SmartCollect.Web.Const
{
	public static class ComptabPolicies
	{
		public const string ModuleName = "backoffice.comptability";
		public const string InitialReversal = "comptability.initialReversal";
		public const string ApproveReversal = "comptability.approveReversal";
		public const string RejetReversal = "comptability.rejetReversal";
		public const string PayerAdherent = "comptability.payerAdherent";

		public static AuthorizationOptions SetComptabPolicies(this AuthorizationOptions options)
		{
			options.AddPolicy(InitialReversal, policy =>
			{
				policy.RequireClaim(ModuleName, "comptability.initialReversal");
			});

			options.AddPolicy(ApproveReversal, policy =>
			{
				policy.RequireClaim(ModuleName, "comptability.approveReversal");
			});

			options.AddPolicy(RejetReversal, policy =>
			{
				policy.RequireClaim(ModuleName, "comptability.rejetReversal");
			});
			
			options.AddPolicy(PayerAdherent, policy =>
			{
				policy.RequireClaim(ModuleName, "comptability.payerAdherent");
			});

			return options;
		}
	}

}
