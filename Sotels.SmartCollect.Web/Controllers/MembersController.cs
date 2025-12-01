using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Sotels.SmartCollect.Web.Const;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Db;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Utilities;
using Sotels.SmartCollect.Web.Validators;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class MembersController : Controller
    {
        private readonly Imember imember;
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly Icollector _icollector;
        private readonly ICollect _collect;
        private readonly IMasterData _masterData;
        private readonly ILogger<MembersController> logger;
        private readonly sc_collectorContext _context;
        private readonly ColorsSettings _colorsSettings;
        private IValidator<Models.Member> _MemberValidator;
        public MembersController(Imember imember, Icollector icollector, sc_collectorContext context,
            IMasterData masterData, IOptions<ColorsSettings> colorsSettings, IValidator<Models.Member> memberValidator,
            ICollect collect, ILogger<MembersController> logger, UserManager<SmartCollectUserIdentity> userManager)
        {
            this.imember = imember;
            _collect = collect;
            _colorsSettings = colorsSettings.Value;
            this.logger = logger;
            _MemberValidator = memberValidator;
            _masterData = masterData;
            _context = context;
            _icollector = icollector;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.MemberActive = "active";
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;

            ViewBag.Location = new SelectList(await _masterData.GetLocations(1), "Locationid", "Name");
            ViewBag.Agencies = new SelectList(new List<Agency> { new() { Agencyid = Guid.Empty, } }, "Agencyid", "Name");
            ViewBag.Zones = new SelectList(await _masterData.GetZones(), "Zonecode", "Name");
            var employee = new Models.EmployeeModel();

            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            if (user != null)
            {
                var employ = await _context.Employee.FirstOrDefaultAsync(e => e.Ididentity == user.Id);
                if (employ != null)
                {
                    employee.Agencyid = employ.Agencyid;
                    employee.Locationid = employ.Locationid;
                    employee.Zonecode = employ.Zonecode;    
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
            if (employee.Agencyid is Guid agencyid && agencyid != Guid.Empty)
            {
                ViewBag.Zones = new SelectList(await _masterData.GetZoneByAgency(agencyid), "Zonecode", "Name");
            }

            return View(employee);
        }

        #region Members
        public async Task<ActionResult> GetMembers()
        {
            try
            {
                //var models = await imember.GetLisMembers();
                return Json(new { data = new List<Member>() });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Member>() });
            }
        }


        public async Task<IActionResult> FilterMembers(string locationId, string agencyId, string collectorStatus, string znecode)
        {
            try
            {
                Guid locatid = Guid.Empty;
                Guid agenid = Guid.Empty;

                if (!string.IsNullOrWhiteSpace(locationId)) { locatid = Guid.Parse(locationId); }
                if (!string.IsNullOrWhiteSpace(agencyId)) { agenid = Guid.Parse(agencyId); }

                var result = await imember.FilterMembers(new SearchModel { ZoneCode = znecode, Locationid = locatid, Agencyid = agenid, CollectorStatus = collectorStatus });
                return Json(result);
            }

            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new List<Models.Collector>());

            }
        }


        public async Task<IActionResult> CreatememberFormAsync()
        {
            try
            {
                ViewBag.Nationalities = new SelectList(await imember.GetCountries(), "Countryisocode2", "Name");
                ViewBag.Genders = new SelectList(await imember.GetListGenders(), "Gendercode", "Value");
                List<Models.Zone> zones = await _masterData.GetZones();

                var employee = new Models.Member();
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                if (user != null)
                {
                    var employ = await _context.Employee.FirstOrDefaultAsync(e => e.Ididentity == user.Id);
                    if (employ != null)
                    {
                        if (employ.Agencyid is Guid && employ.Agencyid != Guid.Empty) { employee.Agencyid = (Guid)employ.Agencyid; }
                        employee.Zonecode = employ.Zonecode;
                        employee.ZonecodeUserCurrent = employ.Zonecode;
                        if (!string.IsNullOrWhiteSpace(employ.Zonecode))
                        {
                            ViewBag.DisabledZone = true;
                        }
                    }
                }

                if (employee.Agencyid is Guid agencyid && agencyid != Guid.Empty)
                {
                    zones = await _masterData.GetZoneByAgency(agencyid);                   
                }

                ViewBag.Zones = new SelectList(zones, "Zonecode", "Name");
                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
                return PartialView("CreateMemberForm", employee);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                ViewBag.Message = "Erreur survenue";
                return PartialView("CreateMemberForm");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadFileMembers(FileMemberImage fileObj)
        {
            try
            {
                var newtest = new StandardResultModel();
                var listmembers = JsonConvert.DeserializeObject<List<Member>>(fileObj.members);

                if (listmembers.Count < 1)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Vérifier le contenu du fichier." });
                }

                var IsSave = await SaveMembersCSVFile(listmembers);

                if (IsSave.IsSuccess)
                {
                    return Json(new StandardResultModel { IsSuccess = true, Message = "Membres enregistrés." });
                }

                return Json(new StandardResultModel { IsSuccess = false, Message = IsSave.Message });

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }

        }

        private async Task<StandardResultModel> SaveMembersCSVFile(List<Member> members)
        {
            try
            {


                if (members.Any())
                {
                    var test = members.Distinct().ToList();
                    //***** Vérifier les Tpe**
                    foreach (var item in test)
                    {

                        if (item.Tel1 == null || item.Login == null || item.Gendercode == null || item.Contactpersonlastname == null || item.Contactpersonfirstname == null)
                        { return new StandardResultModel { IsSuccess = false, Message = $"Renseigner correstement les valeurs." }; }

                    }

                    var model = new MembersMultiple
                    {
                        Members = test
                    };
                    var rescreate = await CreateMultiplUserAccount(model.Members);

                    if (!rescreate.IsSuccess)
                    {
                        return new StandardResultModel { IsSuccess = rescreate.IsSuccess, Message = rescreate.Message };
                    }
                    model.Members = rescreate.Members;
                    var result = await imember.CreateMemberMultipl(model);

                    if (!result.IsSuccess)
                    {
                        foreach (var item in model.Members)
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

        private async Task<StandardResultModel> CreateMultiplUserAccount(List<Member> members)
        {
            try
            {
                List<Member> newMemblist = new();

                string filePath = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/Images/photo_member.jpg"}"; //** Photo d'identité
                byte[] decodedFromBase64 = Convert.FromBase64String(Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath)));

                string filePath2 = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/Images/identity_card.jpg"}"; //**** Pièce d'identité
                byte[] docBase64 = Convert.FromBase64String(Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath2)));

                string filePath3 = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/Images/acte_naissance.png"}"; //*** Docs additifs
                byte[] AdddocBase64 = Convert.FromBase64String(Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath3)));


                List<string> loginstring = members.Select(e => e.Login).ToList();

                var user = await _userManager.Users.Where(e => loginstring.Contains(e.UserName)).FirstOrDefaultAsync();

                if (user == null)
                {
                    foreach (var item in members)
                    {


                        var usermd = new SmartCollectUserIdentity
                        {
                            UserName = item.Login.ToLower(),
                            LockoutEnabled = false,
                            MustChangePassword = true,
                            Email = string.Empty,
                            Type = AccountType.Member,
                            LastPasswordChangedDate = DateTime.UtcNow,
                            TempPassword = generatepassword()
                        };
                        item.Password = usermd.TempPassword;
                        item.Ididentity = usermd.Id;
                        item.Nationnality = "CI";
                        item.IdentityDocument = docBase64;
                        item.IdentityDocumentName = "Pièce d'identité";
                        item.IdentityDocumentReference = GenerateIdentityReference();
                        item.Name = "**";
                        item.Photo = decodedFromBase64;
                        item.Photourl = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(item.Photo));
                        item.AdditionalIdentityDocument = AdddocBase64;
                        item.AdditionalIdentityDocumentName = "Acte de naissance";
                        item.Tel2= string.Empty;
                        item.Memberid = Guid.Empty; item.Membercode = string.Empty;
                        item.ChannelCode = Const.Channel.Web;
                        newMemblist.Add(item);

                        var result = await _userManager.CreateAsync(usermd, usermd.TempPassword);
                 

                        if (!result.Succeeded)
                        {
                            Serilog.Log.Error(result.Errors.First().Description);
                            return new StandardResultModel { IsSuccess = false, Message = result.Errors.First().Description, };
                        }
                    }
                    return new StandardResultModel { Members = newMemblist, IsSuccess = true, Message = "Utilisateur créé avec succès" };
                }
                return new StandardResultModel { IsSuccess = false, Message = $"L'utilisateur {user.UserName} existe déjà." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue lors de la création." };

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
        private static string GenerateIdentityReference()
        {
            Random r = new();
            var codpass = r.Next(1, 9999).ToString().PadLeft(4);
            string referencePusch = $"CNI-{codpass}";
            return referencePusch;
        }
        [HttpPost]
        public async Task<IActionResult> CreateMember(FileMemberImage fileObj)
        {
            try
            {

                Models.Member memb = new();

                try
                {
                    memb = JsonConvert.DeserializeObject<Member>(fileObj.members);
                }
                catch (JsonException ex)
                {
                    // Gérer l'erreur de désérialisation ici
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Données invalides." });
                }

                ValidationResult resultvalid = await _MemberValidator.ValidateAsync(memb);
                if (!resultvalid.IsValid)
                {
                    return Json(new StandardResultModel { ErrorCode = "420", IsSuccess = false, Errors = resultvalid.Errors });
                }


                memb.Photourl = string.Empty; memb.Memberid = Guid.Empty; memb.Membercode = string.Empty;

                string filePath = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/Images/photo_member.jpg"}"; //** Photo d'identité
                byte[] decodedFromBase64 = Convert.FromBase64String(Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath)));

                string filePath2 = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/Images/identity_card.jpg"}"; //**** Pièce d'identité
                byte[] docBase64 = Convert.FromBase64String(Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath2)));

                string filePath3 = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/Images/acte_naissance.png"}"; //*** Docs additifs
                byte[] AdddocBase64 = Convert.FromBase64String(Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath3)));

                memb.Photo = decodedFromBase64;
                memb.Photourl = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(memb.Photo));
                memb.IdentityDocument = docBase64;
                memb.IdentityDocumentName = "Pièce d'identité";
                memb.AdditionalIdentityDocument = AdddocBase64;
                memb.AdditionalIdentityDocumentName = "Acte de naissance";



                if (fileObj.fileIdentityDocument == null || fileObj.fileIdentityDocument.Length < 1)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Choisir une pièce d'identité." });
                }
                if (fileObj.fileAdditionalIdentityDocument == null || fileObj.fileAdditionalIdentityDocument.Length < 1)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Choisir une pièce supplémentaire." });
                }
                if (fileObj.file == null || fileObj.file.Length < 1)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Choisir une photo." });
                }

                using (var ms = new MemoryStream()) //*********** Photo
                {
                    fileObj.file.CopyTo(ms);
                    var fileBytes = ms.ToArray();
                    memb.Photo = fileBytes;
                    memb.Photourl = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(memb.Photo));
                }

                using (var ms = new MemoryStream()) //*********** Pièce d'identité
                {

                    fileObj.fileIdentityDocument.CopyTo(ms);
                    var docBytes = ms.ToArray();
                    memb.IdentityDocument = docBytes;
                    memb.IdentityDocumentName = fileObj.fileIdentityDocument.FileName;

                }

                using (var ms = new MemoryStream())  //*********** Pièce supplémentaire
                {
                    fileObj.fileAdditionalIdentityDocument.CopyTo(ms);
                    var adddocBytes = ms.ToArray();
                    memb.AdditionalIdentityDocument = adddocBytes;
                    memb.AdditionalIdentityDocumentName = fileObj.fileAdditionalIdentityDocument.FileName;
                }

                var newuser = new SmartCollectUserIdentity
                {
                    UserName = memb.Login.ToLower(),
                    LockoutEnabled = false,
                    MustChangePassword = true,
                    Email = string.Empty,
                    Type = AccountType.Member,
                    LastPasswordChangedDate = DateTime.UtcNow,
                    TempPassword = generatepassword()
                };

                var res = await CreateCustomerUserAccount(newuser);

                if (res.IsSuccess)
                {
                    memb.Password = newuser.TempPassword;
                    memb.Ididentity = newuser.Id;
                    memb.ChannelCode = Const.Channel.Web;
                    var result = await imember.CreateMember(memb);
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

        public async Task<IActionResult> Resetpass(string id)
        {

            try
            {

                var memb = await imember.GetSingleMember(id);

                if (memb != null)
                {
                    var result = await PasswordResetAsync(memb.Ididentity);

                    if (result.IsSuccess)
                    {
                        var usertoreset = await _userManager.FindByIdAsync(memb.Ididentity);
                        usertoreset.MustChangePassword = true;
                        usertoreset.TempPassword = result.NewPassword;
                        await _userManager.UpdateAsync(usertoreset);


                        if (memb != null)
                        {

                            memb.Memberid = memb.Memberid;
                            memb.Password = result.NewPassword;
                            memb.Ididentity = memb.Ididentity;
                            memb.Mustchangepass = true;

                            await imember.ResetPassword(memb);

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

        public async Task<IActionResult> ApproveMember(string code)
        {
            try
            {
                var result = await imember.ApproveMember(code);
                return Json(new StandardResultModel { IsSuccess = result.IsSuccess, Message = result.Message });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditForm(string id)
        {
            try
            {
                ViewBag.Nationalities = new SelectList(await imember.GetCountries(), "Countryisocode2", "Name");
                ViewBag.Genders = new SelectList(await imember.GetListGenders(), "Gendercode", "Value");
                List<Models.Zone> zones = await _masterData.GetZones();

                 var model = await imember.GetSingleMember(id);
                if (model != null && model.Photo != null)
                {
                    //ViewBag.ImgUrl = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(model.Photo));
                    ViewBag.ImgUrl = model.Photourl;
                    var activities = await _collect.GetAllActivitiesPending(model.Memberid);
                    ViewBag.Activities = activities;
                }
                ViewBag.membcode = model.Membercode;
                ViewBag.id = model.Memberid;

           
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                if (user != null)
                {
                    var employ = await _context.Employee.FirstOrDefaultAsync(e => e.Ididentity == user.Id);
                    if (employ != null)
                    {
                        if (employ.Agencyid is Guid && employ.Agencyid != Guid.Empty) { model.Agencyid = (Guid)employ.Agencyid; }
                        
                        model.ZonecodeUserCurrent = employ.Zonecode;
                        if (!string.IsNullOrWhiteSpace(employ.Zonecode))
                        {
                            model.Zonecode = employ.Zonecode;
                            ViewBag.DisabledZone = true;
                        }
                    }
                }

                if (model.Agencyid is Guid agencyid && agencyid != Guid.Empty)
                {
                    zones = await _masterData.GetZoneByAgency(agencyid);
                   
                }

                ViewBag.Zones = new SelectList(zones, "Zonecode", "Name");
                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
                if (model == null) { ViewBag.Message = "Ce collecteur n'existe pas."; }
                return PartialView("Edit", model);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                ViewBag.Message = "Erreur survenue";
                return PartialView("Edit");
            }

        }


        [HttpPut]
        public async Task<IActionResult> UpdateMember(FileMemberImage fileObj)
        {
            try
            {
               
                Models.Member memb = new();

                try
                {
                    memb = JsonConvert.DeserializeObject<Member>(fileObj.members);
                }
                catch (JsonException ex)
                {
                    // Gérer l'erreur de désérialisation ici
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Données invalides." });
                }

                ValidationResult resultvalid = await _MemberValidator.ValidateAsync(memb);
                if (!resultvalid.IsValid)
                {
                    return Json(new StandardResultModel { ErrorCode = "420", IsSuccess = false, Errors = resultvalid.Errors });
                }



                memb.Photourl = string.Empty; memb.Memberid = Guid.Empty;

                if (fileObj.fileIdentityDocument != null && fileObj.fileIdentityDocument.Length > 0) //*********** Pièce d'identité
                {
                    using var ms = new MemoryStream();
                    fileObj.fileIdentityDocument.CopyTo(ms);
                    var docBytes = ms.ToArray();
                    memb.IdentityDocument = docBytes;
                    memb.IdentityDocumentName = fileObj.fileIdentityDocument.FileName;
                }
                if (fileObj.fileAdditionalIdentityDocument != null && fileObj.fileAdditionalIdentityDocument.Length > 0) //*********** Pièce supplémentaire
                {
                    using var ms = new MemoryStream();
                    fileObj.fileAdditionalIdentityDocument.CopyTo(ms);
                    var adddocBytes = ms.ToArray();
                    memb.AdditionalIdentityDocument = adddocBytes;
                    memb.AdditionalIdentityDocumentName = fileObj.fileAdditionalIdentityDocument.FileName;
                }
                if (fileObj.file != null && fileObj.file.Length > 0) //*********** Photo
                {
                    using var ms = new MemoryStream();
                    fileObj.file.CopyTo(ms);
                    var fileBytes = ms.ToArray();
                    memb.Photo = fileBytes;
                    memb.Photourl = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(memb.Photo));
                }

                if (!string.IsNullOrWhiteSpace(memb.MemberidString))
                {
                    memb.Memberid = Guid.Parse(memb.MemberidString);
                }
                memb.ChannelCode = Const.Channel.Web;

                var result = await imember.PutMember(memb);
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }
        }
        #endregion

        [HttpGet]
        public async Task<IActionResult> DownloadIdentityDocFIle(string id)
        {
            byte[] data = null;
            try
            {
                var model = await imember.GetSingleMember(id);
                return File(model.IdentityDocument, "application/octet-stream", model.IdentityDocumentName);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return File(data, "application/pdf", "NotFound.pdf");
            }
        }

        [HttpGet]
        public async Task<IActionResult> DownloadAdditionalIdentityFIle(string id)
        {
            byte[] data = null;
            try
            {
                var model = await imember.GetSingleMember(id);
                return File(model.AdditionalIdentityDocument, "application/octet-stream", model.AdditionalIdentityDocumentName);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return File(data, "application/pdf", "NotFound.pdf");
            }
        }

        #region Member's activities
        public async Task<ActionResult> GetAllActivitiesPending(Guid memberid)
        {
            try
            {
                var activities = await _collect.GetAllActivitiesPending(memberid);
                return Json(activities);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new List<Models.Collects.Activity>());
            }
        }

        public async Task<IActionResult> GetMembersActivities(Guid id)
        {
            try
            {
                var res = await _collect.GetMembersActivities(id);

                return Json(new { data = res.ToList() });

            } //*** End Try *****
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Models.Collects.Activity>() });
            }
        }


        public async Task<IActionResult> GetMembersCollectcycles(Guid id)
        {
            try
            {
                var res = await imember.GetMembersCollectcycles(id);

                return Json(new { data = res.ToList() });

            } //*** End Try *****
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Models.Collectcycle>() });
            }
        }

        public async Task<ActionResult<StandardResultModel>> AffiliationActivity(Guid memberid, string[] tableactivity, string activities)
        {
            try
            {

                if (tableactivity.Length < 1)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Sélectionner au moins une activité." });
                }

                List<string> myList = tableactivity.ToList();
                var activitylist = JsonConvert.DeserializeObject<List<Models.Collects.Activity>>(activities);
                var newtest = new StandardResultModel();
                List<Models.Members.CollectCycleMember> cyclMembers = new();
                activitylist = activitylist.Where(e => myList.Contains(e.ActivityId.ToString())).ToList();
                cyclMembers = activitylist.Select(c => new Models.Members.CollectCycleMember
                {
                    ActivityId = c.ActivityId,
                    Memberid = memberid,
                    Name = c.Name,
                    IsTontine = c.IsTontine, Collectcycleid = Guid.Empty,
                    Stake = c.Amount,
                    Negociatedcomission = 0,
                    Cycledaycount = c.IsTontine is true ? c.MemberCount : c.PaymentCount,
                    Isclosed = false
                }).ToList();

                var result = await imember.CreateCycleMemberMulti(cyclMembers);

                return Json(new StandardResultModel { IsSuccess = result.IsSuccess, Message = result.Message });

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMemberActivity([FromBody] DeleteActivityPosRequest request)
        {
            try
            {
                if (request.Activitytodelete == null || !request.Activitytodelete.Any())
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Aucune activité sélectionnée" });
                }

                var model = request.Activitytodelete.Select(e => new Models.Members.MemberActivity
                {
                    ActivityId = e.ActivityId, 
                    Memberid = request.Memberid
                }).ToList();

                var res = await imember.DeleteActivityMemberMulti(model);
                return Json(new StandardResultModel { IsSuccess = res.IsSuccess, Message = res.Message });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }


        #endregion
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

        // File CSV Template
        public async Task<IActionResult> DownloadCSVFile()
        {

            string filePath = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/TemplateFilelist/ListeMemberTemplate.csv"}";
            string tempFile = Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath));
            byte[] decodedFromBase64 = Convert.FromBase64String(tempFile);
            return File(decodedFromBase64, "text/csv", "ListeMemberTemplate.csv");

        }

    }
}
//}
