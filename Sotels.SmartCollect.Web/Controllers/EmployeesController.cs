using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Sotels.SmartCollect.Web.Const;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Db;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Utilities;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class EmployeesController : Controller
    {

        private readonly sc_collectorContext _context;
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly SignInManager<SmartCollectUserIdentity> _signInManager;
        private readonly ILogger<EmployeesController> _logger;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMasterData _masterData;
        private readonly ColorsSettings _colorsSettings;
        private string ModalHeaderColor;
        private IValidator<Models.EmployeeModel> _EmployeeValidator;
        public EmployeesController(sc_collectorContext context, IValidator<Models.EmployeeModel> employeeValidator,
            ILogger<EmployeesController> logger, IOptions<ColorsSettings> colorsSettings, IMasterData masterData,
            UserManager<SmartCollectUserIdentity> userManager,
            SignInManager<SmartCollectUserIdentity> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _logger = logger; _colorsSettings = colorsSettings.Value;
            _userManager = userManager;
            _signInManager = signInManager;
            _EmployeeValidator = employeeValidator;
            _context = context;
            _masterData = masterData;
            _roleManager = roleManager;
        }
        // GET: EmployeesController
        public async Task<IActionResult> Index()
        {
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;
            ModalHeaderColor = _colorsSettings.ModalHeaderColor;
            ViewBag.ParamètresOpen = "show";
            ViewBag.EmployesActive = "active";

            ViewBag.Location = new SelectList(await _masterData.GetLocations(1), "Locationid", "Name");
            ViewBag.Agencies = new SelectList(new List<Agency> { new() { Agencyid = Guid.Empty, } }, "Agencyid", "Name");
            var employee = new Models.EmployeeModel();

            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            if (user != null)
            {

                var employ = await _context.Employee.FirstOrDefaultAsync(e => e.Ididentity == user.Id);
                if (employ != null)
                {
                    employee.Agencyid = employ.Agencyid;
                    employee.Locationid = employ.Locationid;
                }
            }

            if (employee.Locationid is Guid locationId && locationId != Guid.Empty)
            {
                ViewBag.Agencies = new SelectList(await _masterData.GetAgencyByLocation((Guid)employee.Locationid), "Agencyid", "Name");

            }
            if (employee.Agencyid is Guid && employee.Agencyid != Guid.Empty)
            {
                ViewBag.Agencies = new SelectList(await _masterData.GetAgencies(), "Agencyid", "Name");
            }

            return View(employee);
        }

        public async Task<ActionResult> CreateAsync()
        {
            
            ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;

            ViewBag.Zones = new SelectList(new List<Models.Zone> { new() { Zonecode = "", Name = "Toutes les zones" } }, "Zonecode", "Name");
            ViewBag.Location = new SelectList(await _masterData.GetLocations(1), "Locationid", "Name");
            ViewBag.Agencies = new SelectList(new List<Agency> { new() { Agencyid = Guid.Empty, } }, "Agencyid", "Name");
            var employee = new Models.EmployeeModel();

            var currentuser = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.DisabledLocation = false;
            ViewBag.DisabledAgency = false;
            ViewBag.DisabledZone = false;

            if (currentuser != null)
            {

                var employ = await _context.Employee.FirstOrDefaultAsync(e => e.Ididentity == currentuser.Id);
                if (employ != null)
                {
                    employee.Agencyid = employ.Agencyid;
                    employee.Locationid = employ.Locationid;
                    employee.Zonecode = employ.Zonecode;

                    employee.AgencyidUserCurrent = employ.Agencyid;
                    employee.LocationidUserCurrent = employ.Locationid;
                    employee.ZonecodeUserCurrent = employ.Zonecode;

                    if (employ.Locationid is Guid locationid && locationid != Guid.Empty)
                    {
                        ViewBag.DisabledLocation = true;

                    }
                    if (employ.Agencyid is Guid agen && agen != Guid.Empty)
                    {
                        ViewBag.DisabledAgency = true;

                    }
                    if (!string.IsNullOrWhiteSpace(employ.Zonecode))
                    {
                        ViewBag.DisabledZone = true;
                    }
                }

            }

            if (employee.Locationid is Guid locationId && locationId != Guid.Empty)
            {
                ViewBag.Agencies = new SelectList(await _masterData.GetAgencyByLocation((Guid)employee.Locationid), "Agencyid", "Name");

            }           
            if (employee.Agencyid is Guid && employee.Agencyid != Guid.Empty)
            {
                ViewBag.Zones = new SelectList(await _masterData.GetZoneByAgency((Guid)employee.Agencyid), "Zonecode", "Name");

            }

            return PartialView(employee);
        }
        public async Task<ActionResult> GetAllEmployees()
        {
            try
            {
                return Json(new { data = new List<EmployeeModel>() });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString(), ex.InnerException);
                return Json(new { data = new List<EmployeeModel>() });
            }
        }


        public async Task<IActionResult> FilterEmployeess(string locationId, string agencyId, string collectorStatus)
        {
            try
            {
                var locations = await _masterData.GetLocations(1);
                var agencies = await _masterData.GetAgencies();
                var zones = await _masterData.GetZones();
                Guid locatid = Guid.Empty;
                Guid agenid = Guid.Empty;

                if (!string.IsNullOrWhiteSpace(locationId)) { locatid = Guid.Parse(locationId); }
                if (!string.IsNullOrWhiteSpace(agencyId)) { agenid = Guid.Parse(agencyId); }

                var query = _context.Employee.Where(e => e.Idemployee != Guid.Empty);

                if (locatid != Guid.Empty)
                {
                    query = query.Where(e => e.Locationid.Equals(locatid));
                }

                if (agenid != Guid.Empty)
                {
                    query = query.Where(e => e.Agencyid.Equals(agenid));
                }

                var employees = await query.Select(p => new Models.EmployeeModel
                {
                    Email = p.Email,
                    Login = p.Login,
                    FullName = $"{p.Lastname} {p.Firstname}",
                    LocationName = GetLocationName(locations, p.Locationid),
                    AgencyName = GetAgencyName(agencies, p.Agencyid),
                    ZonName = GetZoneName(zones, p.Zonecode),
                    Idemployee = p.Idemployee,
                    Ididentity = p.Ididentity,
                    Statuemploye = p.Isactive == true ? "Activé" : "Désactivé"
                }).ToListAsync();

                if (!string.IsNullOrWhiteSpace(collectorStatus))
                {
                    employees = employees.Where(e => e.Statuemploye.Equals(collectorStatus)).ToList();
                }
                return Json(employees);
            }

            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new List<Models.EmployeeModel>());

            }
        }


        private static string GetLocationName(List<Models.LocationMd> locations, Guid? Locationid)
        {
            string result = "";
            if (locations.Any())
            {
                if (Locationid is Guid locationid && locationid != Guid.Empty)
                {
                    result = locations.Where(e => e.Locationid.Equals(locationid)).Select(r => r.Name).FirstOrDefault();
                }
            }
            return result;
        }

        private static string GetAgencyName(List<Models.Agency> agencies, Guid? Agencyid)
        {
            string result = "";
            if (agencies.Any())
            {
                if (Agencyid is Guid agencyid && agencyid != Guid.Empty)
                {
                    result = agencies.Where(e => e.Agencyid.Equals(agencyid)).Select(r => r.Name).FirstOrDefault();
                }
            }
            return result;
        }

        private static string GetZoneName(List<Models.Zone> zones, string ZoneCode)
        {
            string result = "";
            if (zones.Any())
            {
                if (!string.IsNullOrWhiteSpace(ZoneCode))
                {
                    result = zones.Where(e => e.Zonecode.Equals(ZoneCode)).Select(r => r.Name).FirstOrDefault();
                }
            }
            return result;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<StandardResultModel> CreateAsync(Models.EmployeeModel model)
        {
            try
            {

                ValidationResult resultvalid = await _EmployeeValidator.ValidateAsync(model);
                if (!resultvalid.IsValid)
                {
                    //  resultvalid.AddToModelState(this.ModelState);
                    return new StandardResultModel { ErrorCode = "420", IsSuccess = false, Errors = resultvalid.Errors };
                }


                var existlogin = await _context.Employee.AnyAsync(e => e.Login.ToLower() == model.Login.ToLower());
                var existmobile1 = await _context.Employee.AnyAsync(e => e.Mob1 == model.Mob1);
                var existmail = await _context.Employee.AnyAsync(e => e.Email == model.Email);

                if (existlogin)
                {
                    return (new StandardResultModel { IsSuccess = false, Message = "L'identifiant existe déjà" });
                }
                if (existmobile1)
                {
                    return (new StandardResultModel { IsSuccess = false, Message = "Le mobile1 existe déjà" });
                }
                if (existmail)
                {
                    return (new StandardResultModel { IsSuccess = false, Message = "L'email existe déjà" });
                }


                var employee = new Employee()
                {
                    Address = model.Address != null ? model.Address : string.Empty,
                    Email = model.Email != null ? model.Email : string.Empty,
                    Job = model.Job,
                    Idemployee = Guid.NewGuid(),
                    Firstname = model.Firstname,
                    Lastname = model.Lastname,
                    Gender = model.Gender,
                    Mob1 = model.Mob1,
                    Agencyid = model.Agencyid,
                    Locationid = model.Locationid,
                    Zonecode = model.Zonecode,
                    Login = model.Login.ToLower(),
                    Isactive = true
                };

                var password = generatepassword();
                employee.Password = password;
                var user = new SmartCollectUserIdentity
                {
                    UserName = model.Login.ToLower(),
                    Email = model.Email,
                    PhoneNumber = model.Mob1,
                    Type = AccountType.Employee,
                    LastPasswordChangedDate = DateTime.UtcNow,
                    LockoutEnabled = false,
                    MustChangePassword = true,
                    TempPassword = password
                };

                var newuser = _userManager.FindByNameAsync(user.UserName).Result;
                if (newuser != null)
                {
                    return (new StandardResultModel { IsSuccess = true, Message = $"L'identifiant créé {user.UserName} existe déjà." });
                }
                var result = await _userManager.CreateAsync(user, password);
               if (result.Succeeded)
                {
                    employee.Ididentity = user.Id;
                    _context.Employee.Add(employee);
                    await _context.SaveChangesAsync();
                    return (new StandardResultModel { IsSuccess = true, Message = "Utilisateur créé." });
                }


                return (new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString(), ex);
                return (new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });

            }

        }

        [HttpPost]
        public async Task<IActionResult> UploadFileEmployees(FileEmployeeImage fileObj)
        {
            try
            {
                var newtest = new StandardResultModel();
                var listemployee = JsonConvert.DeserializeObject<List<EmployeeModel>>(fileObj.Employees);

                if (listemployee.Count < 1)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Vérifier le contenu du fichier." });
                }

                var IsSave = await SaveEmployeesCSVFile(listemployee);

                if (IsSave.IsSuccess)
                {
                    return Json(new StandardResultModel { IsSuccess = true, Message = "Utilisateurs enregistrés." });
                }

                return Json(new StandardResultModel { IsSuccess = false, Message = IsSave.Message });

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }

        }

        private async Task<StandardResultModel> SaveEmployeesCSVFile(List<EmployeeModel> employees)
        {
            try
            {


                if (employees.Any())
                {
                    var test = employees.Distinct().ToList();
                    //***** Vérifier les Tpe**
                    foreach (var item in test)
                    {

                        if (item.Mob1 == null || item.Login == null || item.Gender == null || item.Lastname == null || item.Firstname == null)
                        { return new StandardResultModel { IsSuccess = false, Message = $"Renseigner correstement les valeurs." }; }

                    }

                    var md = employees.Select(model => new Employee()
                    {
                        Address = model.Address,
                        Email = model.Email,
                        Job = model.Job,
                        Idemployee = Guid.NewGuid(),
                        Firstname = model.Firstname,
                        Lastname = model.Lastname,
                        Gender = model.Gender,
                        Mob1 = model.Mob1,
                        Agencyid = model.Agencyid,
                        Locationid = model.Locationid,
                        Zonecode = model.Zonecode,
                        Login = model.Login,
                        Isactive = true
                    }).ToList();

                    var rescreate = await CreateMultiplUserAccount(md);

                    if (!rescreate.IsSuccess)
                    {
                        return new StandardResultModel { IsSuccess = rescreate.IsSuccess, Message = rescreate.Message };
                    }

                    _context.Employee.AddRange(md);
                    await _context.SaveChangesAsync();
                    return (new StandardResultModel { IsSuccess = true, Message = "Utilisateur créé." });


                }
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" };

            }
        }

        private async Task<StandardResultModel> CreateMultiplUserAccount(List<Employee> employees)
        {
            try
            {
                List<Employee> newEmployeeslist = new();

                List<string> loginstring = employees.Select(e => e.Login).ToList();

                var user = await _userManager.Users.Where(e => loginstring.Contains(e.UserName)).FirstOrDefaultAsync();

                if (user == null)
                {
                    foreach (var item in employees)
                    {
                        var usermd = new SmartCollectUserIdentity
                        {
                            UserName = item.Login.ToLower(),
                            LockoutEnabled = false,
                            MustChangePassword = true,
                            Email = string.Empty,
                            Type = AccountType.Employee,
                            LastPasswordChangedDate = DateTime.UtcNow,
                            TempPassword = generatepassword()
                        };
                        item.Password = usermd.TempPassword;
                        item.Ididentity = usermd.Id;
                        newEmployeeslist.Add(item);

                        var result = await _userManager.CreateAsync(usermd, usermd.TempPassword);
                      

                        if (!result.Succeeded)
                        {
                            Serilog.Log.Error(result.Errors.First().Description);
                            return new StandardResultModel { IsSuccess = false, Message = result.Errors.First().Description, };
                        }
                    }
                    return new StandardResultModel { Employees = newEmployeeslist, IsSuccess = true, Message = "Utilisateur créé avec succès" };
                }
                return new StandardResultModel { IsSuccess = false, Message = $"L'utilisateur {user.UserName} existe déjà." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue lors de la création." };

            }
        }
        public async Task<ActionResult> EditAsync(Guid id)
        {
            try
            {

                ViewBag.Location = new SelectList(new List<LocationMd>(), "Locationid", "Name");
                ViewBag.Zones = new SelectList(new List<Models.Zone> { new() { Zonecode = "", Name = "Toutes les zones" } }, "Zonecode", "Name");
                ViewBag.Agencies = new SelectList(new List<Agency> { new() { Agencyid = Guid.Empty, } }, "Agencyid", "Name");

                var employee = await _context.Employee
                    .Select(employ => new Models.EmployeeModel
                    {
                        Address = employ.Address,
                        Email = employ.Email,
                        Job = employ.Job,
                        Idemployee = employ.Idemployee,
                        Firstname = employ.Firstname,
                        Lastname = employ.Lastname,
                        Gender = employ.Gender,
                        Mob1 = employ.Mob1,
                        Agencyid = employ.Agencyid,
                        Locationid = employ.Locationid,
                        Zonecode = employ.Zonecode,
                        Ididentity = employ.Ididentity,
                        Login = employ.Login,
                        Password = employ.Password,
                    }).FirstOrDefaultAsync(e => e.Idemployee == id);

                ViewBag.UserId = employee.Ididentity;
                var user = await _userManager.FindByIdAsync(employee.Ididentity);
                if (user == null)
                {
                    ModelState.AddModelError("UserId", $"Cet utilisateur n'existe pas.");
                    return PartialView(employee);
                }

                employee.MustChangePassword = user.MustChangePassword;
                ViewBag.UserName = user.UserName;
                var rolesModel = new List<Models.ManageUserRolesModel>();
                var roles = await _roleManager.Roles.Where(e => e.Name != SmartCollectRoles.Client).ToListAsync();
                foreach (var role in roles)
                {
                    var userRolesViewModel = new Models.ManageUserRolesModel
                    {
                        RoleId = role.Id,
                        RoleName = role.Name
                    };
                    if (await _userManager.IsInRoleAsync(user, role.Name))
                    {
                        userRolesViewModel.Selected = true;
                    }
                    else
                    {
                        userRolesViewModel.Selected = false;
                    }
                    rolesModel.Add(userRolesViewModel);
                }

                ViewBag.Roles = rolesModel;


                var currentuser = await _userManager.FindByNameAsync(User.Identity.Name);
                ViewBag.DisabledLocation = false;
                ViewBag.DisabledAgency = false;
                ViewBag.DisabledZone = false;

                if (currentuser != null)
                {
                   
                    var employ = await _context.Employee.FirstOrDefaultAsync(e => e.Ididentity == currentuser.Id);
                    if (employ != null)
                    {
                        employee.Agencyid = employ.Agencyid;
                        employee.Locationid = employ.Locationid;
                        employee.Zonecode = employ.Zonecode;

                        employee.AgencyidUserCurrent = employ.Agencyid;
                        employee.LocationidUserCurrent = employ.Locationid;
                        employee.ZonecodeUserCurrent = employ.Zonecode;

                        if (employ.Locationid is Guid locationid && locationid != Guid.Empty)
                        {
                            ViewBag.DisabledLocation = true;

                        }
                        if (employ.Agencyid is Guid agen && agen != Guid.Empty)
                        {
                            ViewBag.DisabledAgency = true;

                        }
                        if (!string.IsNullOrWhiteSpace(employ.Zonecode))
                        {
                            ViewBag.DisabledZone = true;
                        }
                    }

                }
                ViewBag.Location = new SelectList(await _masterData.GetLocations(1), "Locationid", "Name");
                if (employee.Locationid is Guid locationId && locationId != Guid.Empty)
                {
                    ViewBag.Agencies = new SelectList(await _masterData.GetAgencyByLocation(locationId), "Agencyid", "Name");
                }

                if (employee.Agencyid is Guid agencyid && agencyid != Guid.Empty)
                {
                    ViewBag.Zones = new SelectList(await _masterData.GetZoneByAgency(agencyid), "Zonecode", "Name");

                }


                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;

                return PartialView(employee);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return NotFound(ex.Message);

            }
        }

        [HttpPost]
        public async Task<StandardResultModel> UpdateEmployee(EmployeeModel model)
        {
            try
            {
                ValidationResult resultvalid = await _EmployeeValidator.ValidateAsync(model);
                if (!resultvalid.IsValid)
                {
                    //  resultvalid.AddToModelState(this.ModelState);
                    return (new StandardResultModel { ErrorCode = "420", IsSuccess = false, Errors = resultvalid.Errors });
                }
                var employee = await _context.Employee.FirstOrDefaultAsync(e => e.Idemployee == model.Idemployee);

                if (employee == null)
                {
                    return (new StandardResultModel { IsSuccess = false, Message = "Utilisateur n'existe pas." });
                }

                if (model.Address != null)
                {
                    employee.Address = model.Address;
                }
                if (model.Email != null) { employee.Email = model.Email; }

                employee.Job = model.Job;
                employee.Firstname = model.Firstname;
                employee.Lastname = model.Lastname;
                employee.Gender = model.Gender;
                employee.Mob1 = model.Mob1;
                employee.Login = model.Login;
                employee.Agencyid = model.Agencyid;
                employee.Locationid = model.Locationid;
                employee.Zonecode = model.Zonecode;

                await _context.SaveChangesAsync();
                return (new StandardResultModel { IsSuccess = true, Message = "Modification effectuée." });

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString(), ex);
                return (new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });

            }

        }

        [HttpGet]
        public async Task<IActionResult> ManageRoles(string id)
        {
            ViewBag.UserId = id;
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                ViewBag.ErrorMessage = $"User with Id = {id} cannot be found";
                return NotFound();//View("NotFound");
            }
            ViewBag.UserName = user.UserName;
            var model = new List<Models.ManageUserRolesModel>();
            var roles = await _roleManager.Roles.ToListAsync();
            foreach (var role in roles)
            {
                var userRolesViewModel = new Models.ManageUserRolesModel
                {
                    RoleId = role.Id,
                    RoleName = role.Name
                };
                if (await _userManager.IsInRoleAsync(user, role.Name))
                {
                    userRolesViewModel.Selected = true;
                }
                else
                {
                    userRolesViewModel.Selected = false;
                }
                model.Add(userRolesViewModel);
            }
            return PartialView(model);
        }

        [HttpPost]
        public async Task<IActionResult> ManageRoles(List<Models.ManageUserRolesModel> model, string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return Json(new StandardResultModel { IsSuccess = false, Message = "L'utilisateur n'existe pas." });

            }
            var roles = await _userManager.GetRolesAsync(user);
            var result = await _userManager.RemoveFromRolesAsync(user, roles);
            if (!result.Succeeded)
            {

                return Json(new StandardResultModel { IsSuccess = false, Message = "Cannot remove user existing roles" });
                //ModelState.AddModelError("", "Cannot remove user existing roles");
                //return PartialView(model);
            }
            result = await _userManager.AddToRolesAsync(user, model.Where(x => x.Selected).Select(y => y.RoleName));
            if (!result.Succeeded)
            {
                //ModelState.AddModelError("", "Cannot add selected roles to user");
                //return PartialView(model);
                return Json(new StandardResultModel { IsSuccess = false, Message = "Cannot add selected roles to user" });

            }
            //  return PartialView("Edit", employee);

            return Json(new StandardResultModel { IsSuccess = true, Message = "Succès" });
            //  return PartialView(model); //RedirectToAction("Index");
        }

        public async Task<IActionResult> Resetpass(Guid id)
        {

            try
            {
                var user = await _context.Employee.FirstOrDefaultAsync(e => e.Idemployee == id);


                if (user != null)
                {
                    var result = await PasswordResetAsync(user.Ididentity);

                    if (result.IsReset)
                    {
                        user.Password = result.NewPassword;
                        var usertoreset = await _userManager.FindByIdAsync(user.Ididentity);
                        usertoreset.MustChangePassword = true;
                        await _userManager.UpdateAsync(usertoreset);
                        await _context.SaveChangesAsync();

                        return Json(new StandardResultModel { IsSuccess = true, Message = result.ErrorMessage });

                    }
                    else
                    {
                        return Json(new StandardResultModel { IsSuccess = result.IsReset, Message = result.ErrorMessage });

                    }



                }

                return Json(new StandardResultModel { IsSuccess = false, Message = "L'utilisateur n'existe pas." });


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }
        }
        public async Task<IActionResult> ActiveUser(Guid id)
        {
            try
            {
                var user = await _context.Employee.FirstOrDefaultAsync(e => e.Idemployee == id);

                if (user != null)
                {
                    user.Isactive = true;
                    await _context.SaveChangesAsync();

                    return Json(new StandardResultModel { IsSuccess = true, Message = "Uilisateur activé." });
                }
                return Json(new StandardResultModel { IsSuccess = false, Message = "L'utilisateur n'existe." });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }

        }

        public async Task<IActionResult> DisableUser(Guid id)
        {
            try
            {
                var user = await _context.Employee.FirstOrDefaultAsync(e => e.Idemployee == id);

                if (user != null)
                {
                    user.Isactive = false;
                    await _context.SaveChangesAsync();

                    return Json(new StandardResultModel { IsSuccess = true, Message = "Uilisateur désactivé." });
                }
                return Json(new StandardResultModel { IsSuccess = false, Message = "L'utilisateur n'existe." });

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }

        }
        private static string generatepassword()
        {
            Random rnd = new Random();
            int y = rnd.Next(15, 34);  // creates a number between 15 and 33
            int m = rnd.Next(35, 44);   // creates a number between 35 and 43
            int second = rnd.Next(45, 54);  // creates a number between 45 and 53
            int d = rnd.Next(55, 85);  // creates a number between 55 and 84
            var t = $"{d}{m}{y}{second}";
            return t;
        }
        public async Task<AccountResetModelResult> PasswordResetAsync(string Id)
        {
            Random r = new Random();
            try
            {
                var usertoreset = await _userManager.FindByIdAsync(Id);
                if (usertoreset == null) return new AccountResetModelResult { IsReset = false, ErrorMessage = "User not found", NewPassword = string.Empty };
                var userToken = await _userManager.GeneratePasswordResetTokenAsync(usertoreset);

                var pass = r.Next(1, 99999999).ToString().PadLeft(8);
                var resetUserPassCheck = await _userManager.ResetPasswordAsync(usertoreset, userToken, pass);
                if (!resetUserPassCheck.Succeeded)
                {
                    var msg = String.Join(Environment.NewLine, resetUserPassCheck.Errors.Select(e => $"{e.Code}-{e.Description}"));
                    _logger?.LogError(msg);
                    return new AccountResetModelResult { IsReset = false, ErrorMessage = msg, NewPassword = string.Empty };

                }
                return new AccountResetModelResult { IsReset = true, NewPassword = pass, ErrorMessage = "Mot de passe réinitialisé!" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new AccountResetModelResult { IsReset = false, ErrorMessage = "Erreur survenue.", NewPassword = string.Empty };

            }
        }
        // File CSV Template
        public async Task<IActionResult> DownloadCSVFile()
        {

            string filePath = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/TemplateFilelist/ListeEmployeeTemplate.csv"}";
            string tempFile = Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath));
            byte[] decodedFromBase64 = Convert.FromBase64String(tempFile);
            return File(decodedFromBase64, "text/csv", "ListeEmployeeTemplate.csv");

        }

    }
}
