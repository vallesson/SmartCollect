using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Options;
using Sotels.SmartCollect.Web.CustomsData;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Db;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Models.UserProfiles;
using System.Data;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class EmployeeProfilController : Controller
    {
        private readonly ColorsSettings _colorsSettings;
        private readonly sc_collectorContext _context;
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly SignInManager<SmartCollectUserIdentity> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        SmartCollectClaimsAndProfiles _claimsAndProfiles;

        public EmployeeProfilController(IOptions<ColorsSettings> colorsSettings,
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
        // GET: EmployeeProfilController
        public ActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> AddToProfileAsync(string id)
        {
            ViewBag.UserId = id;
            // Obtenez les rôles de l'utilisateur
          var user =   await _userManager.FindByIdAsync(id);
          var userRoles = await _userManager.GetRolesAsync(user);
            // Obtenez tous les rôles
          var profiles = _roleManager.Roles.Select(o => new Profiles { Id = o.Id, Name = o.Name }).ToList();
            // Filtrez les rôles qui ne sont pas assignés à l'utilisateur
            var rolesNotAssignedToUser = profiles.Where(role => !userRoles.Contains(role.Name)).ToList();


            ViewData["Profiles"] = new SelectList(rolesNotAssignedToUser, "Id", "Name");

            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> AddToProfileAsync(string userId, string[] profiles)
        {
            try
            {
                var ids = string.Join(";", profiles);
                var profiles_ids = ids.Split(";");
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Cet utilisateur n'existe pas." });

                var listprofil = _roleManager.Roles.ToList().Where(e => profiles_ids.Contains(e.Id));
                foreach (var item in listprofil)
                {
                    if (await _userManager.IsInRoleAsync(user, item.Name))
                        continue;

                    var result2 = await _userManager.AddToRoleAsync(user, item.Name);
                    if (!result2.Succeeded)
                        return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
                }

                return Json(new StandardResultModel { IsSuccess = true, Message = "Effectué !!" });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }
        }

        public async Task<IActionResult> GetUserProfiles(string id)
        {
            try
            {
                //*** La liste des profiles d'un utilisateur *******//
                var user = await _userManager.FindByIdAsync(id);
                if (user != null)
                {
                    var roles_names = await _userManager.GetRolesAsync(user);
                    var roles = _roleManager.Roles.ToList()
                        .Where(e => roles_names.Contains(e.Name))
                        .Select(o=> new Profiles { Id = o.Id, Name = o.Name}).ToList();
                    return Json(new { data = roles });
                }
                Serilog.Log.Error("L'utilisateur n'existe pas");
                return Json(new List<Profiles>());

            } //*** End Try *****
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Profiles>() });
            }
        }

        public async Task<JsonResult> RemoveToProfile(string userId, string profileId)
        {

            try
            {
                IdentityResult result;
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Cet utilisateur n'existe pas." });
                var role = await _roleManager.FindByIdAsync(profileId);
                if (role == null)
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Profil non trouvé." });

                result = await _userManager.RemoveFromRoleAsync(user, role.Name);
                if (result.Succeeded)
                    return Json(new StandardResultModel { IsSuccess = true, Message = "Profil supprimé." });

                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }

        }
    }
}
