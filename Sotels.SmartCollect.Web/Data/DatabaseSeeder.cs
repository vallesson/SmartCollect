using Microsoft.AspNetCore.Identity;

namespace Sotels.SmartCollect.Web.Data
{
    public class DatabaseSeeder
    {      
        public const string Administrator = "#Administrators";
        public const string BasicRole = "Basic";
        internal static async Task SeedRolesAndAdminAsync(UserManager<SmartCollectUserIdentity> userManager, RoleManager<IdentityRole> roleManager)
        {
            try
            {
                //seed default roles
                await roleManager.CreateAsync(new IdentityRole(Administrator));
                await roleManager.CreateAsync(new IdentityRole(BasicRole));
        

                //Seed admin User
                var admin = new SmartCollectUserIdentity
                {
                    UserName = "admin",
                    Email = "admin@SmartCollect.com",
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true
                };

                var user = await userManager.FindByNameAsync(admin.UserName);
                if (user == null)
                {
                    var result = await userManager.CreateAsync(admin, "P@ssw0rd");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(admin, Administrator);
                    }
                    else
                    {
                        string message = string.Empty;
                        foreach (var error in result.Errors)
                        {
                            message += $"{error.Code} : {error.Description}{Environment.NewLine}";
                        }
                        throw new Exception(message);
                    }
                }
            }
            catch (Exception ex)
            {
               Serilog.Log.Error(ex.ToString());
            }
        }
    }
}
