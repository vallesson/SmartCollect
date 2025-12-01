using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Sotels.SmartCollect.Web.CustomsData;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Db;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Models.UserProfiles;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class PermissionsController : Controller
    {
        private readonly ColorsSettings _colorsSettings;
        private readonly sc_collectorContext _context;
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly SignInManager<SmartCollectUserIdentity> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        SmartCollectClaimsAndProfiles _claimsAndProfiles;

        public PermissionsController(IOptions<ColorsSettings> colorsSettings,
             UserManager<SmartCollectUserIdentity> userManager, sc_collectorContext context,
            SignInManager<SmartCollectUserIdentity> signInManager, IOptions<SmartCollectClaimsAndProfiles> claimsAndProfiles,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _claimsAndProfiles = claimsAndProfiles.Value;
            _roleManager = roleManager;
            _colorsSettings = colorsSettings.Value;
        }
        // GET: PermissionsController
        public ActionResult Index()
        {
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;
            ViewBag.ParamètresOpen = "show";
            ViewBag.PermissionActive = "active";
            return View();
        }

        public async Task<ActionResult> GetModulesPermissions()
        {
            try
            {

                List<PermissionsMd> allpermissions = _claimsAndProfiles.Permissions
                                        .Where(items => items != null)
                                        .SelectMany(items => items.Claims.Select(item => new PermissionsMd
                                        {
                                            Description = item.Description,
                                            Label = items.Label,
                                            Module = items.Module,
                                            Droit = item.Label,
                                            Name = item.Name
                                        }))
                                        .ToList();


                return Json(new { data = allpermissions });
            
            }
            catch (Exception ex)
            {
              Serilog.Log.Error(ex.ToString(), ex.InnerException);
              return Json(new { data = new List<PermissionsMd>() });
            }
        }

    }
}
