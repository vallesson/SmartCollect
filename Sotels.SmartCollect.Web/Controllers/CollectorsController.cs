using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Sotels.SmartCollect.Web.Const;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Db;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Utilities;
using Sotels.SmartCollect.Web.Validators;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
  
    public class CollectorsController : Controller
    {
        private readonly Icollector _icollector;
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly IMasterData _masterData;
        private readonly sc_collectorContext _context;
        private readonly ILogger<CollectorsController> logger;
        private readonly ColorsSettings _colorsSettings;
        private IValidator<Models.Collector> _CollectorValidator;
        public CollectorsController(Icollector icollector, sc_collectorContext context, IValidator<Models.Collector> collectorValidator,
            IOptions<ColorsSettings> colorsSettings, UserManager<SmartCollectUserIdentity> userManager, ILogger<CollectorsController> logger, IMasterData masterData)
        {
            _icollector = icollector;
            this.logger = logger;
            _context = context;
            _CollectorValidator = collectorValidator;   
            _userManager = userManager;
            _colorsSettings = colorsSettings.Value;
            _masterData = masterData;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.CollectorsActive = "active";
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;

            ViewBag.Location = new SelectList(await _masterData.GetLocations(1), "Locationid", "Name");
            ViewBag.Agencies = new SelectList(new List<Agency> { new() { Agencyid = Guid.Empty, } }, "Agencyid", "Name");
            var employee = new Models.EmployeeModel();

            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            if(user != null)
            {

                var employ = await _context.Employee.FirstOrDefaultAsync(e=> e.Ididentity == user.Id);   
                if(employ != null)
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

        #region Filter
        public async Task<IActionResult> FilterCollectors(string locationId, string agencyId, string collectorStatus)
        {
            try
            {
                Guid locatid = Guid.Empty;
                Guid agenid = Guid.Empty;
               
                if (!string.IsNullOrWhiteSpace(locationId)){ locatid = Guid.Parse(locationId); }
                if (!string.IsNullOrWhiteSpace(agencyId)) { agenid = Guid.Parse(agencyId); }

                var result = await _icollector.FilterCollectors(new SearchModel { Locationid = locatid, Agencyid = agenid, CollectorStatus = collectorStatus });
                return Json(result);
            }

            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new List<Models.Collector>());

            }
        }
            #endregion

            #region Importation csv

            private static StandardResultModel VerifyGuidValue(UploadCollectorFiles fileObj)
        {
            try
            {
                var listcollectors = JsonConvert.DeserializeObject<List<GuidMd>>(fileObj.CollectorList);
                bool val = true;
                //foreach (var item in listcollectors)
                //{
                //     val = Guid.TryParse(item.Agencyid, out _);
                //    if (!val)
                //    {
                //        return new StandardResultModel { IsSuccess = false, Message = $"Vérifier l'agence de {item.Contactpersonlastname} {item.Contactpersonfirstname}" };
                //    }
                //}
                var coll = listcollectors.Where(e => !Guid.TryParse(e.Agencyid, out _)).FirstOrDefault();

                if (coll != null)
                {
                    return new StandardResultModel { IsSuccess = false, Message = $"Vérifier l'agence de {coll.Contactpersonlastname} {coll.Contactpersonfirstname}" };
                }
                return new StandardResultModel { IsSuccess = true };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" };
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadFileCollector(UploadCollectorFiles fileObj)
        {

            try
            {
                var result = VerifyGuidValue(fileObj);

                if (!result.IsSuccess)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = result.Message });
                }

                var newtest = new StandardResultModel();
                var listcollectors = JsonConvert.DeserializeObject<List<Models.Collector>>(fileObj.CollectorList);

                if (listcollectors.Count < 1)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Vérifier le contenu du fichier." });
                }
                var res = new StandardResultModel();

                // charger les données

                var IsSave = await SaveCollectorCSVFile(listcollectors);

                if (IsSave.IsSuccess)
                {
                    return Json(new StandardResultModel { IsSuccess = true, Message = "Collecteurs enregistrés." });
                }

                return Json(new StandardResultModel { IsSuccess = false, Message = IsSave.Message });


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }



        private async Task<StandardResultModel> SaveCollectorCSVFile(List<Models.Collector> collectrs)
        {
            try
            {


                if (collectrs.Any())
                {
                    var test = collectrs.Distinct().ToList();
                    //***** Vérifier les Tpe**
                    foreach (var item in test)
                    {
                        if (item.Tel1 == null || item.Login == null || item.Gendercode == null || item.Contactpersonlastname == null || item.Contactpersonfirstname == null)
                        { return new StandardResultModel { IsSuccess = false, Message = $"Renseigner correstement les valeurs." }; }

                    }

                    test.ForEach(coll =>
                    {
                        coll.AgencyName = string.Empty;
                        coll.AgencyidUserCurrent = Guid.Empty;
                        coll.Collectorcode = string.Empty;
                        coll.Contactpersondob = DateTime.Now;
                        coll.FullName = string.Empty;
                        coll.Ididentity = string.Empty;
                        coll.Locationid = Guid.Empty;
                        coll.LocationidUserCurrent = Guid.Empty;
                        coll.Maxallowedamountperday = 0;
                        coll.Name = string.Empty;
                        coll.Nationnality = string.Empty;
                        coll.Password = string.Empty;
                        coll.Statut = string.Empty;
                        coll.Tel2 = string.Empty;
                        coll.ZonecodeUserCurrent = string.Empty;
                        coll.Zones = new List<Models.Zone>();
                    });

                    var model = new CollectorMultiple
                    {
                        Collectors = test
                    };
                    var rescreate = await CreateMultiplUserAccount(model.Collectors);

                    if (!rescreate.IsSuccess)
                    {
                        return new StandardResultModel { IsSuccess = rescreate.IsSuccess, Message = rescreate.Message };
                    }
                    var result = await _icollector.CreateCollectorMultipl(model);

                    if (!result.IsSuccess)
                    {
                        foreach (var item in model.Collectors)
                        {
                            var user = await _userManager.FindByNameAsync(item.Login);
                            await _userManager.DeleteAsync(user);
                        }
                    }
                    return new StandardResultModel { IsSuccess = result.IsSuccess, Message = result.Message };


                }
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" };

            }
        }

        private async Task<StandardResultModel> CreateMultiplUserAccount(List<Models.Collector> collectrs)
        {
            try
            {
                List<Models.Collector> newcollectlist = new();

                List<string> loginstring = collectrs.Select(e => e.Login).ToList();

                var user = await _userManager.Users.Where(e => loginstring.Contains(e.UserName)).FirstOrDefaultAsync();



                if (user == null)
                {
                    foreach (var item in collectrs)
                    {


                        var usermd = new SmartCollectUserIdentity
                        {
                            UserName = item.Login.ToLower(),
                            LockoutEnabled = false,
                            MustChangePassword = true,
                            Type = AccountType.Collector,
                            LastPasswordChangedDate = DateTime.UtcNow,
                            Email = string.Empty,
                            TempPassword = generatepassword()
                        };
                        item.Password = usermd.TempPassword;
                        item.Ididentity = usermd.Id;
                        newcollectlist.Add(item);

                        var result = await _userManager.CreateAsync(usermd, usermd.TempPassword);
                       
                        if (!result.Succeeded)
                        {
                            Serilog.Log.Error(result.Errors.First().Description);
                            return new StandardResultModel { IsSuccess = false, Message = result.Errors.First().Description, };
                        }
                    }
                    return new StandardResultModel { Collectors = newcollectlist, IsSuccess = true, Message = "Utilisateur créé avec succès" };
                }
                return new StandardResultModel { IsSuccess = false, Message = $"L'utilisateur {user.UserName} existe déjà." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue lors de la création." };

            }
        }


        // File CSV Template
        public async Task<IActionResult> DownloadCSVFile()
        {

            string filePath = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/TemplateFilelist/ListeCollector.csv"}";
            string tempFile = Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath));
            byte[] decodedFromBase64 = Convert.FromBase64String(tempFile);
            return File(decodedFromBase64, "text/csv", "ListeCollectorTemplate.csv");

        }

        #endregion


        public async Task<ActionResult> GetListCollectors()
        {
            try
            {
                return Json(new { data = new List<Models.Collector>() });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Models.Collector>() });
            }
        }


        #region Collector Zones 
        public async Task<IActionResult> GetListCollectZone(Guid collectorid)
        {
            try
            {
                var res = await _icollector.GetCollectZoneList(collectorid);
                return Json(new { data = res });

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return Json(new { data = new List<Models.Zone>() });
            }
        }

        public async Task<IActionResult> GetZoneNoAffected(Guid collectorid)
        {
            try
            {
                var listzone = await _icollector.GetZoneNoAffected(collectorid);
                return Json(listzone);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                ViewBag.Message = "Erreur survenue";
                return Json(new List<Models.Zone>());
            }
        }


        public async Task<IActionResult> AffiliationZoneCollector(Guid collectorid, string[] tablezone)
        {
            try
            {
                
                if (tablezone == null || tablezone.Length < 1)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Sélectionner au moins une zone." });
                }

                List<Models.CollectorZone> collectzones = tablezone.Select(zone => new Models.CollectorZone
                {
                    Zonecode = zone,
                    Name = string.Empty,
                    Collectorid = collectorid
                }).ToList();

                var result = await _icollector.AffiliationZoneCollector(collectzones);
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Erreur lors de l'affiliation des zones.");
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }



        [HttpPost]
        // [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCollectZone(string zonetodelete, Guid id)
        {
            try
            {
                var collzonelist = JsonConvert.DeserializeObject<List<CollectorZone>>(zonetodelete);
                var result = await _icollector.DeleteZoneCollector(collzonelist);
                return Json(result);

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }


        #endregion Collectors Zones
        [HttpGet]
        public async Task<IActionResult> EditForm(Guid id)
        {
            try
            {

                #region Location / Agencies               
               
                ViewBag.Location = new SelectList(await _masterData.GetLocations(1), "Locationid", "Name");
                List<Agency> agencies = new List<Agency>();
                #endregion


                ViewBag.Nationalities = new SelectList(await _icollector.GetCountryList(), "Countryisocode2", "Name");
                ViewBag.Genders = new SelectList(await _icollector.GetGenderList(), "Gendercode", "Value");
                ViewBag.collectorid = id;
              
                var collector = await _icollector.GetOneCollector(id);
                var currentuser = await _userManager.FindByNameAsync(User.Identity.Name); //******* Get user cuurent
                ViewBag.DisabledLocation = false;
                ViewBag.DisabledAgency = false;
                ViewBag.DisabledZone = false;

                if (currentuser != null)
                {

                    var employ = await _context.Employee.FirstOrDefaultAsync(e => e.Ididentity == currentuser.Id); //******* If user curent is employee
                    if (employ != null)
                    {
                        if (employ.Agencyid is Guid && employ.Agencyid != Guid.Empty) 
                        { 
                            collector.Agencyid = (Guid)employ.Agencyid;
                        }

                        
                        collector.AgencyidUserCurrent = employ.Agencyid;
                        collector.LocationidUserCurrent = employ.Locationid;
                        collector.ZonecodeUserCurrent = employ.Zonecode;

                        if (employ.Locationid is Guid locationid && locationid != Guid.Empty)
                        {
                            ViewBag.DisabledLocation = true;
                            collector.Locationid = (Guid)employ.Locationid;

                        }
                       if (employ.Agencyid is Guid agen && agen != Guid.Empty)
                        {
                            ViewBag.DisabledAgency = true;

                        }
                        if (!string.IsNullOrWhiteSpace(employ.Zonecode))
                        {
                            ViewBag.DisabledZone = true;
                        }



                        if (employ.Locationid is Guid locationId && locationId != Guid.Empty)
                        {
                            ViewBag.Agencies = new SelectList(await _masterData.GetAgencyByLocation((Guid)employ.Locationid), "Agencyid", "Name");

                        }

                        if (employ.Agencyid == null || employ.Agencyid == Guid.Empty)
                        {
                          ViewBag.Agencies = new SelectList(await _masterData.GetAgencyByLocation(collector.Locationid), "Agencyid", "Name");

                        }
                    }

                }

               

               
                ViewBag.CommissioIsfix = collector.CommissioIsfix;
                ViewBag.FullName = $"{collector.Contactpersonlastname} {collector.Contactpersonfirstname}";
                ViewBag.Agencyid = collector.Agencyid;
                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
                if (collector == null) { ViewBag.Message = "Ce collecteur n'existe pas."; }
                return PartialView("Edit", collector);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                ViewBag.Message = "Erreur survenue";
                return PartialView("Edit",new Models.Collector());
            }

        }


        //******** Afficher le formulaire de création ***/
        public async Task<IActionResult> CreateCollectorFormAsync()
        {
            try
            {

                var locations = await _masterData.GetLocations(1);

                ViewBag.Location = new SelectList(locations, "Locationid", "Name");
              
                var collector = new Models.Collector();
                var currentuser = await _userManager.FindByNameAsync(User.Identity.Name);
                ViewBag.DisabledLocation = false;
                ViewBag.DisabledAgency = false;
                ViewBag.DisabledZone = false;

                if (currentuser != null)
                {

                    var employ = await _context.Employee.FirstOrDefaultAsync(e => e.Ididentity == currentuser.Id);
                    if (employ != null)
                    {
                        if(employ.Agencyid is Guid && employ.Agencyid != Guid.Empty) { collector.Agencyid = (Guid)employ.Agencyid; }
                        
                      

                        collector.AgencyidUserCurrent = employ.Agencyid;
                        collector.LocationidUserCurrent = employ.Locationid;
                        collector.ZonecodeUserCurrent = employ.Zonecode;

                        if (employ.Locationid is Guid locationid && locationid != Guid.Empty)
                        {
                            ViewBag.DisabledLocation = true;
                            collector.Locationid = (Guid)employ.Locationid;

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

                if (collector.Locationid is Guid locationId && locationId != Guid.Empty)
                {
                    ViewBag.Agencies = new SelectList(await _masterData.GetAgencyByLocation(collector.Locationid), "Agencyid", "Name");

                }

                ViewBag.Nationalities = new SelectList(await _icollector.GetCountryList(), "Countryisocode2", "Name");
                ViewBag.Genders = new SelectList(await _icollector.GetGenderList(), "Gendercode", "Value");
                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
                return PartialView("CreateCollectorForm", collector);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                ViewBag.Message = "Erreur survenue";
                return PartialView("CreateCollectorForm");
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
        //Créer un collecteur
        [HttpPost]
        public async Task<IActionResult> CreateCollector(FileCollectorImage Obj)
        {

            try
            {
               
                Models.Collector collectorM = new();

                try
                {
                    collectorM = JsonConvert.DeserializeObject<Models.Collector>(Obj.collector);
                }
                catch (JsonException ex)
                {
                    // Gérer l'erreur de désérialisation ici
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Données invalides." });
                }

                ValidationResult resultvalid = await _CollectorValidator.ValidateAsync(collectorM);
                if (!resultvalid.IsValid)
                {
                    return Json(new StandardResultModel { ErrorCode = "420", IsSuccess = false, Errors = resultvalid.Errors });
                }



                var newuser = new SmartCollectUserIdentity
                {
                    UserName = collectorM.Login.ToLower(),
                    LockoutEnabled = false,
                    MustChangePassword = true,
                    Type = AccountType.Collector,
                    LastPasswordChangedDate = DateTime.UtcNow,
                    Email = string.Empty,
                    TempPassword = generatepassword()
                };
                var res = await CreateCustomerUserAccount(newuser);

                if (res.IsSuccess)
                {
                    collectorM.Password = newuser.TempPassword;
                    collectorM.Ididentity = newuser.Id;
                    collectorM.Name = collectorM.Name ?? string.Empty;
                    collectorM.Statut = string.Empty;
                    collectorM.AgencyName = string.Empty;
                    collectorM.Nationnality = collectorM.Nationnality ?? string.Empty;
                    collectorM.Collectorcode = string.Empty;
                    collectorM.Locationid = Guid.Empty;

                    var result = await _icollector.CreateCollector(collectorM);

                    if (!result.IsSuccess)
                    {
                        var user = await _userManager.FindByIdAsync(newuser.Id);
                        await _userManager.DeleteAsync(user);
                    }
                    return Json(result);
                }

                return Json(res);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }
        }


        //Modifier un collecteur
        [HttpPut]
        public async Task<IActionResult> UpdateCollector(FileCollectorImage Obj)
        {
            try
            {
               
                Models.Collector collectorM = new();

                try
                {
                    collectorM = JsonConvert.DeserializeObject<Models.Collector>(Obj.collector);
                }
                catch (JsonException ex)
                {
                    // Gérer l'erreur de désérialisation ici
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Données invalides." });
                }

                ValidationResult resultvalid = await _CollectorValidator.ValidateAsync(collectorM);
                if (!resultvalid.IsValid)
                {
                    return Json(new StandardResultModel { ErrorCode = "420", IsSuccess = false, Errors = resultvalid.Errors });
                }

                collectorM.Name = collectorM.Name ?? string.Empty;
                collectorM.Statut = string.Empty;
                collectorM.AgencyName = string.Empty;
                collectorM.Nationnality = collectorM.Nationnality ?? string.Empty;
                collectorM.Collectorcode = string.Empty;
                collectorM.Locationid = Guid.Empty;

                var result = await _icollector.UpdateCollector(collectorM);
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }
        }

        public async Task<IActionResult> Resetpass(Guid id)
        {

            try
            {
                var collector = await _icollector.GetOneCollector(id);


                if (collector != null)
                {
                    var result = await PasswordResetAsync(collector.Ididentity);

                    if (result.IsSuccess)
                    {
                        var usertoreset = await _userManager.FindByIdAsync(collector.Ididentity);
                        usertoreset.MustChangePassword = true;
                        usertoreset.TempPassword = result.NewPassword;
                        await _userManager.UpdateAsync(usertoreset);


                        if (collector != null)
                        {
                            Models.Collector collector1 = new Models.Collector()
                            {
                                Collectorid = collector.Collectorid,
                                Name = collector.Name,
                                Collectorcode = collector.Collectorcode,
                                Contactpersonlastname = collector.Contactpersonlastname,
                                Contactpersonfirstname = collector.Contactpersonfirstname,
                                Gendercode = collector.Gendercode,
                                Contactpersondob = collector.Contactpersondob,
                                Nationnality = collector.Nationnality,
                                Tel1 = collector.Tel1,
                                Tel2 = collector.Tel2,
                                Ididentity = collector.Ididentity,
                                Password = result.NewPassword,
                                Login = collector.Login,
                                Email = collector.Email,
                                Isactive = collector.Isactive,
                                Mustchangepass = true,
                                Maxallowedamountperday = collector.Maxallowedamountperday
                            };

                            await _icollector.UpdateCollector(collector1);


                            return Json(new StandardResultModel { IsSuccess = true, Message = result.Message });

                        }
                    }
                    else
                    {
                        return Json(new StandardResultModel { IsSuccess = result.IsSuccess, Message = result.Message });

                    }



                }

                return Json(new StandardResultModel { IsSuccess = false, Message = "Le collecteur n'existe pas." });


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }

        }

        public async Task<StandardResultModel> PasswordResetAsync(string Id)
        {
            Random r = new Random();
            try
            {
                var usertoreset = await _userManager.FindByIdAsync(Id);
                if (usertoreset == null) return new StandardResultModel { IsSuccess = false, Message = "User not found", NewPassword = string.Empty };
                var userToken = await _userManager.GeneratePasswordResetTokenAsync(usertoreset);

                var pass = r.Next(1, 99999999).ToString().PadLeft(8);
                var resetUserPassCheck = await _userManager.ResetPasswordAsync(usertoreset, userToken, pass);
                if (!resetUserPassCheck.Succeeded)
                {
                    var msg = String.Join(Environment.NewLine, resetUserPassCheck.Errors.Select(e => $"{e.Code}-{e.Description}"));
                    Serilog.Log.Error(msg);
                    return new StandardResultModel { IsSuccess = false, Message = msg, NewPassword = string.Empty };

                }
                return new StandardResultModel { IsSuccess = true, NewPassword = pass, Message = "Mot de passe réinitialisé!" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue.", NewPassword = string.Empty };

            }
        }
        private async Task<StandardResultModel> CreateCustomerUserAccount(SmartCollectUserIdentity usermd)
        {
            try
            {
                var newuser = await _userManager.FindByNameAsync(usermd.UserName);
                if (newuser == null)
                {
                    var result = await _userManager.CreateAsync(usermd, usermd.TempPassword);
                
                    if (!result.Succeeded)
                    {
                        Serilog.Log.Error(result.Errors.First().Description);
                        return new StandardResultModel { IsSuccess = false, Message = result.Errors.First().Description, };
                    }
                    return new StandardResultModel { IsSuccess = true, Message = "Utilisateur créé avec succès" };
                }
                return new StandardResultModel { IsSuccess = false, Message = $"L'utilisateur {usermd.UserName} existe déjà." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue lors de la création." };

            }
        }
        //**** List Collector pos  ******/
        public async Task<IActionResult> GetListCollectPos(Guid collectorid)
        {
            List<Models.Tms.PosMd> listpos = new();
            var jsonObject = new { data = listpos.ToList() };
            try
            {
                var res = await _masterData.GetListCollectorPos(collectorid);
                return Json(new { data = res.ToList() });

            } //*** End Try *****
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Models.Tms.PosMd>() });
            }
        }
    }
}
