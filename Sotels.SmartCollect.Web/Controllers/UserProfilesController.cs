using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Sotels.SmartCollect.Web.CustomsData;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Db;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Models.UserProfiles;
using System.Security;
using System.Security.Claims;
using System.Xml.Linq;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class UserProfilesController : Controller
    {
        private readonly ColorsSettings _colorsSettings;
        private readonly sc_collectorContext _context;
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly SignInManager<SmartCollectUserIdentity> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        SmartCollectClaimsAndProfiles _claimsAndProfiles;

        public UserProfilesController(IOptions<ColorsSettings> colorsSettings,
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

        // GET: UserProfilesController
        public ActionResult Index()
        {
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;
            ViewBag.ParamètresOpen = "show";
            ViewBag.UserProfileActive = "active";
            return View();
        }


        public async Task<ActionResult> GetProfiles()
        {
            try
            {
                var roles = _roleManager.Roles.ToList();
                return Json(new { data = roles });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<UserProfileVM>() });
            }
        }

        // GET: UserProfilesController/Create
        public ActionResult Create()
        {
            ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateAsync(UserProfileVM model)
        {
            try
            {
                var role = await _roleManager.FindByNameAsync(model.Name);
                if (role != null)
                {
                    return Json(new AccountCreationResult { ErrorMessage = $"{model.Name} existe déjà.", IsSuccess = false });
                }
                IdentityResult result = await _roleManager.CreateAsync(new IdentityRole(model.Name));
                if (result.Succeeded)
                {
                    return Json(new AccountCreationResult { ErrorMessage = "Profile créé.", IsSuccess = true });
                }
                else
                    return Json(new AccountCreationResult { ErrorMessage = "Erreur survenue.", IsSuccess = false });

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new AccountCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" });
            }
        }

        // GET: UserProfilesController/Edit/5
        public async Task<ActionResult> EditAsync(string id, string name)
        {
            ViewBag.ProfileId = id;
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;
            ViewBag.ProfileName = name;
            ViewBag.ParamètresOpen = "show";
            ViewBag.UserProfileActive = "active";
            ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> EditName(string id)
        {
            var md = new UserProfileVM();
            var role = await _roleManager.FindByIdAsync(id);
            if(role != null) { md.Label = role.Name; md.Id = role.Id; md.Name = role.Name; }
            ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
            return PartialView("EditNameform", md);
        }

        [HttpPut]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Updateprofile([FromForm] UserProfileVM userProfileVM)
        {
            try
            {
                IdentityRole roleToEdit = await _roleManager.FindByIdAsync(userProfileVM.Id);
                if (roleToEdit == null)
                {
                    return Json(new AccountCreationResult { ErrorMessage = "Le role n'existe pas.", IsSuccess = false });
                }
                if (roleToEdit.Name != userProfileVM.Name)
                {
                    roleToEdit.Name = userProfileVM.Name;
                }
                var role = await _roleManager.FindByNameAsync(userProfileVM.Name);
                if (role != null)
                {
                    return Json(new AccountCreationResult { ErrorMessage = $"{userProfileVM.Name} existe déjà.", IsSuccess = false });
                }
                IdentityResult result = await _roleManager.UpdateAsync(roleToEdit);
                if (result.Succeeded)
                {
                    return Json(new AccountCreationResult { ErrorMessage = "Profile modifié.", IsSuccess = true });
                }
                else
                    return Json(new AccountCreationResult { ErrorMessage = "Erreur survenue.", IsSuccess = false });

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new AccountCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" });
            }
        }

        public async Task<IActionResult> AddMemberAsync(string id)
        {
            ViewBag.ProfileId = id;

            var role = await _roleManager.FindByIdAsync(id);
            // Obtenez les utilisateurs du rôle
            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
            // Obtenez tous les utilisateurs
            var allUsers = await _userManager.Users.Where(e=> e.Type.Equals(Data.AccountType.Employee)).ToListAsync();            
            // Filtrez les utilisateurs qui ne sont pas dans le rôle
            var usersNotInRole = allUsers.Where(user => !usersInRole.Contains(user)).ToList();
            var listUser = usersNotInRole.Select(e => new ProfileMemberVM { Id = e.Id, Username = e.UserName }).ToList();

            ViewData["Users"] = new SelectList(listUser, "Id", "Username");
            return PartialView();
        }

        [HttpPost()]
        public async Task<IActionResult> AddMemberAsync(string profileId, string[] id)
        {
            try
            {
                var ids = string.Join(";", id);
                var users_Ids = ids.Split(";");
                var role = await _roleManager.FindByIdAsync(profileId);
                if (role == null)
                    return NotFound($"profile Id : {profileId} not found");

                var users = _userManager.Users.ToList().Where(e => e.Type.Equals(Data.AccountType.Employee) && users_Ids.Contains(e.Id));
                foreach (var item in users)
                {
                    var isInRole = await _userManager.IsInRoleAsync(item, role.Name);
                    if (isInRole)
                        continue;
                    var result2 = await _userManager.AddToRoleAsync(item, role.Name);
                    if (!result2.Succeeded)
                        return Json(result2);
                }

                return Json(new { id = ids });
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        private async Task<List<ProfileMemberVM>> GetListMember(string id)
        {
            List<ProfileMemberVM> members = new();
            IdentityRole role = await _roleManager.FindByIdAsync(id);
            if (role == null)
                return members;

            //seul les employés sont sucestibles d'être manipulé , 
            //les agents et les clients ne connaissent pas de mouvement de profil 

            var userslist = await _userManager.GetUsersInRoleAsync(role.Name);

            if (userslist?.Any() == true)
            {
                members.AddRange(userslist.Select(a => new ProfileMemberVM
                {
                    Id = a.Id,
                    Username = a.UserName
                }));
            }
            return members;
        }
        public async Task<ActionResult> GetMembers(string id)
        {
            try
            {
                ViewBag.ProfileId = id;

                var members = await GetListMember(id);

                return Json(new { data = members });
                //return Ok(members);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString(), ex.InnerException);
                return Json(new { data = new List<ProfileMemberVM>() });
            }
        }
        //* **** RemovePermission
        [HttpPost]
        public async Task<JsonResult> RemoveMembers(string profileId, string userId)
        {          
            IdentityResult result;
            var user = await _userManager.FindByIdAsync(userId);
           
            var role = await _roleManager.FindByIdAsync(profileId);           

            result = await _userManager.RemoveFromRoleAsync(user, role.Name);

            var members = await GetListMember(profileId);
            return Json(members);

        }

        public async Task<ActionResult> GetModulesPermissions()
        {
            try
            {
                List<PermissionsMd> allpermissions = new List<PermissionsMd>();
                
                var permiss = _claimsAndProfiles.Permissions.ToList();

                if (permiss.Any())
                {
                    foreach (var items in permiss)
                    {
                        if (items != null)
                        {
                            foreach (var item in items.Claims)
                            {
                                var md = new PermissionsMd { Label = items.Label, Module = items.Module, Droit = item.Label, Name = item.Name };
                                allpermissions.Add(md);
                            }



                        }
                    }
                }

                return Json(new { data = allpermissions });
                //return Ok(permissions);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString(), ex.InnerException);
                return Json(new { data = new List<PermissionsMd>() });
            }
        }

        public async Task<ActionResult> GetPermissions(string id)
        {
            try
            {
                List<PermissionsMd> permissionsMds = new List<PermissionsMd>();

                IdentityRole role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                    return NotFound("profile not found !");
                var claims = await _roleManager.GetClaimsAsync(role);
                var permissions = claims.Select(e => _claimsAndProfiles.GetAccesEntry(e.Type, e.Value));

                if (permissions.Any())
                {
                    foreach (var item in permissions)
                    {
                        if (item != null)
                        {
                            var md = new PermissionsMd { Label = item.Label, Module = item.Module, Droit = item.Right.Label, Name = item.Right.Name };
                            permissionsMds.Add(md);
                        }
                    }
                }

                return Json(new { data = permissionsMds });
                //return Ok(permissions);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString(), ex.InnerException);
                return Json(new { data = new List<PermissionsMd>() });
            }

        }

        public async Task<IActionResult> AddPermissionAsync(string id, string name)
        {
            ViewBag.ProfileId = id;
            ViewBag.ProfileName = name;
            ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
            var modules = _claimsAndProfiles.Permissions
                          .Select(e => new AccessEntry() { Label = e.Label, Module = e.Module });
          //  var t = modules.ToList().;

            ViewBag.Modules = new SelectList(modules, "Module", "Label");
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> AddPermissionAsync(string id, string namepof, string service, string[] claimValue)
        {
            try
            {
                List<PermissionsMd> permissionsMds = new();
                var s_claimValue = string.Join(";", claimValue);

                IdentityRole role = await _roleManager.FindByIdAsync(id);
                var perms = s_claimValue.Split(";");
                foreach (var item in perms)
                {
                    Claim claim = new(service, item, ClaimValueTypes.String);
                    IdentityResult result = await _roleManager.AddClaimAsync(role, claim);
                }
             
                if (role == null)
                    return NotFound("profile not found !");
                var claims = await _roleManager.GetClaimsAsync(role);
                var permissions = claims.Select(e => _claimsAndProfiles.GetAccesEntry(e.Type, e.Value));
             
                if (permissions.ToList().Count > 0)
                {
                    foreach (var item in permissions)
                    {
                        if (item != null)
                        {
                            var md = new PermissionsMd { Label = item.Label, Module = item.Module, Droit = item.Right.Label, Name = item.Right.Name };
                            permissionsMds.Add(md);
                        }
                    }
                }

              
                return Json(permissionsMds);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(null);
            }
        }

        //* **** RemovePermission
        [HttpPost]
        public async Task<JsonResult> RemovePermission(string profileId, string moduleName, string permission)
        {
            // var s_claimValue = string.Join(";", claimValue);
            List<PermissionsMd> permissionsMds = new List<PermissionsMd>();

            IdentityRole role = await _roleManager.FindByIdAsync(profileId);

            Claim claim = new Claim(moduleName, permission, ClaimValueTypes.String);
            var claims = await _roleManager.GetClaimsAsync(role);
            var claimToDelete = claims.FirstOrDefault(c => c.Type == moduleName && c.Value == permission);
            IdentityResult result = await _roleManager.RemoveClaimAsync(role, claimToDelete);

            var permissions = claims.Select(e => _claimsAndProfiles.GetAccesEntry(e.Type, e.Value));

            if (permissions.ToList().Count > 0)
            {
                foreach (var item in permissions)
                {
                    if (item != null)
                    {
                        var md = new PermissionsMd { Label = item.Label, Module = item.Module, Droit = item.Right.Label, Name = item.Right.Name };
                        permissionsMds.Add(md);
                    }
                }
            }

            return Json(permissionsMds);
        }

        public async Task<IActionResult> GetClaimByServiceAsync(string id, string service, string nameprof)
        {
            var result = _claimsAndProfiles.Permissions.FirstOrDefault(e => e.Module == service);
            var role = await _roleManager.FindByIdAsync(id);
            var roleclaims = await _roleManager.GetClaimsAsync(role);
            List<string> rolclaimstring = roleclaims.Select(e=> e.Value.ToLower()).ToList();

            var test = result.Claims.Where(e=> !rolclaimstring.Contains(e.Name)).ToList();


            //ViewBag.Agency = new SelectList(result,"Name","Label");
            //   return PartialView("Agent/Create");
            return Json(test) ;

        }



    }
}
