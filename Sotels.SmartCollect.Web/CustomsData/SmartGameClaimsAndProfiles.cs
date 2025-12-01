using System.Collections.Generic;
using System.Linq;
namespace Sotels.SmartCollect.Web.CustomsData
{
    public class SmartCollectClaimsAndProfiles
    {
        public const string BuiltInAdministrator = "#Administrators";
        public static string[] BuilInRoles { get; } = { BuiltInAdministrator/*, BuiltInAgent, BuiltInEmployee, BuiltInPublic */};
        public IEnumerable<SmartCollectPermission> Permissions { get; set; }
        public IEnumerable<DefaultRole> DefaultRoles { get; set; }


        public AccessEntry GetAccesEntry(string model, string claimValue)
        {
            var permission = Permissions.FirstOrDefault(e => e.Module == model);
            if (permission != null)
            {
                var claim = permission.Claims.FirstOrDefault(e => e.Name == claimValue);
                if (claim == null)
                    return null;
                return new AccessEntry() { Label = permission.Label, Module = permission.Module, Right = claim };
            }
            return null;
        }
    }
   
}
