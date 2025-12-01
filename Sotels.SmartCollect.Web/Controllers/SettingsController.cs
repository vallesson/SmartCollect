using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Models.Collects;
using Sotels.SmartCollect.Web.Validators;
using System;
using System.Security.Policy;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class SettingsController : Controller
    {
        private readonly Icollector _icollector;
        private readonly Imember _imember;
        private readonly IMasterData _masterData;
        private readonly ICollect _collect;
        private readonly IPayment _payment;
        private readonly ColorsSettings _colorsSettings;
        private readonly ILogger<SettingsController> logger;
        private IValidator<Models.Zone> _ZoneValidator;
        private IValidator<Models.Collects.Activity> _ActivityValidator;
        public SettingsController(Icollector icollector, Imember imember, IOptions<ColorsSettings> colorsSettings,
            IValidator<Models.Zone> zoneValidator, IValidator<Models.Collects.Activity> activityValidator,
            IMasterData masterData, IPayment payment, ICollect collect, ILogger<SettingsController> logger)
        {
            _imember = imember;
            _icollector = icollector;
            _payment = payment;
            _ZoneValidator = zoneValidator;
            _ActivityValidator = activityValidator; 
            _colorsSettings = colorsSettings.Value;
            _masterData = masterData;
            this.logger = logger;
            _collect = collect;
        }
        // GET: SettingsController
        public ActionResult Index()
        {
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;
            ViewBag.ParamètresOpen = "show";
            ViewBag.SettingsActive = "active";
            return View();
        }


        #region Config GateWay

        public async Task<ActionResult> GetGateWay()
        {
            try
            {
                var models = await _payment.GetSettingApiPayement();

                return Json(new { data = models });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Models.SettingApiPaymentMd>() });
            }
        }

        public async Task<IActionResult> CreateGatewayForm()
        {
            try
            {
                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
                return PartialView("GateWaySeting/CreateGatewayForm", new Models.SettingApiPaymentMd());
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                ViewBag.Message = "Erreur survenue";
                return PartialView("GateWaySeting/CreateGatewayForm");
            }
        }
        // POST: SettingsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGateWay([FromForm] Models.SettingApiPaymentMd md)
        {
            try
            {
                var res = VerifyGuidValue(md);
                if (!res.IsSuccess)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = res.Message });
                }
                md.MerchantId = Guid.Parse(md.MerchantIdString);
                var result = await _payment.CreateSetting(md);
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }
        }
        private static StandardResultModel VerifyGuidValue(Models.SettingApiPaymentMd md)
        {
            try
            {

                bool test = Guid.TryParse(md.MerchantIdString, out _);
                if (!test)
                {
                    return new StandardResultModel { IsSuccess = false, Message = $"Vérifier le MerchantId" };
                }
                return new StandardResultModel { IsSuccess = true };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" };
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditGateWayForm(Guid id)
        {
            try
            {
                var model = await _payment.GetsingleListSetting(id);
                ViewBag.code = id;
                ViewBag.Message = null;
                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
                return PartialView("GateWaySeting/EditGateWayForm", model);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                ViewBag.Message = "Erreur survenue";
                return PartialView("GateWaySeting/EditGateWayForm");
            }

        }

        // POST: SettingsController/Edit/5
        [HttpPut]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateGateWay([FromForm] Models.SettingApiPaymentMd md)
        {
            try
            {
                md.MerchantId = Guid.Parse(md.MerchantIdString);
                var result = await _payment.UpdateSetting(md);
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }
        }




        #endregion Config GateWay

        public async Task<ActionResult> Getzones()
        {
            try
            {
                var models = await _masterData.GetZones();

                return Json(new { data = models });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Models.Zone>() });
            }
        }
        public async Task<ActionResult> GetZoneCollect(string code)
        {
            try
            {
                var models = await _masterData.GetZoneCollectors(code);
                return Json(new { data = models });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Collector>() });
            }
        }

        public async Task<IActionResult> CreateZoneForm()
        {
            try
            {
                var agencies = await _masterData.GetAgencies();

                ViewBag.Agency = new SelectList(agencies, "Agencyid", "Name");
                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
                return PartialView("Zones/CreateZoneForm", new Models.Zone());
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                ViewBag.Message = "Erreur survenue";
                return PartialView("Zones/CreateZoneForm");
            }
        }

        public async Task<IActionResult> CreateformLocation(int parentid)
        {
            var locationM = new LocationMd { Parentid = parentid };
            ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
            return PartialView("Location/Createform", locationM);
        }

        public async Task<IActionResult> CreateformSiege(int parentid)
        {
            var locationM = new Siege { Parentid = parentid };
            ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
            return PartialView("Location/CreateformSiege", locationM);
        }

        [HttpGet]
        public async Task<IActionResult> LocationEditForm(Guid id)
        {
            try
            {
                var location1 = await _masterData.GetSingleLocationAsync(id);
                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
                return PartialView("Location/Editform", location1);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return PartialView("Location/Editform", new LocationMd());
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditformSiege(Guid id)
        {
            try
            {
                var location = await _masterData.GetSingleLocationAsync(id);
                var md = new Siege
                {
                    Createdby = location.Createdby,
                    Parentid = location.Parentid,
                    Datecreation = location.Datecreation,
                    Dateupdate = location.Dateupdate,
                    Locationid = location.Locationid,
                    Name = location.Name,
                    Updateby = location.Updateby,
                };
                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
                return PartialView("Location/EditformSiege", md);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return PartialView("Location/Editform", new Siege());
            }
        }


        // *********** Agency ********************
        public async Task<IActionResult> CreateAgencyform()
        {

            var locations = await _masterData.GetLocations(1);

            ViewBag.Location = new SelectList(locations, "Locationid", "Name");
            var agency = new Agency();
            ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
            return PartialView("Agency/CreateAgencyform", agency);
        }


        [HttpGet]
        public async Task<IActionResult> AgencyEditForm(Guid id)
        {


            var locations = await _masterData.GetLocations(1);


            ViewBag.Location = new SelectList(locations, "Locationid", "Name");
            ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;

            var agency = await _masterData.GetSingleAgency(id);

            ViewBag.Name = agency.Name;
            ViewBag.AgencyCode = id;

            return PartialView("Agency/AgencyEditForm", agency);
        }





        // POST: SettingsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateZone([FromForm] Models.Zone zone)
        {
            try
            {
                ValidationResult resultvalid = await _ZoneValidator.ValidateAsync(zone);
                if (!resultvalid.IsValid)
                {
                    //  resultvalid.AddToModelState(this.ModelState);
                    return Json(new StandardResultModel { ErrorCode = "420", IsSuccess = false, Errors = resultvalid.Errors });
                }

                zone.Zonecode = string.Empty; zone.AgencyName = string.Empty; zone.StatusString = string.Empty; zone.CollectorName = string.Empty;  
                var result = await _masterData.CreateZones(zone);
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return Json(new StandardResultModel { ErrorCode = "500", IsSuccess = false, Message = "Erreur survenue." });
            }
        }


        [HttpGet]
        public async Task<IActionResult> EditForm(string id)
        {
            try
            {
                var model = await _masterData.GetSingleZone(id);
                ViewBag.code = id;

                if (model == null) { ViewBag.Message = "Cette zone n'existe pas."; }

                var agencies = await _masterData.GetAgencies();

                ViewBag.Agency = new SelectList(agencies, "Agencyid", "Name");

                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;

                return PartialView("Zones/Edit", model);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                ViewBag.Message = "Erreur survenue";
                return PartialView("Zones/Edit");
            }

        }

        // POST: SettingsController/Edit/5
        [HttpPut]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateZone([FromForm] Models.Zone zone)
        {
            try
            {
                ValidationResult resultvalid = await _ZoneValidator.ValidateAsync(zone);
                if (!resultvalid.IsValid)
                {
                    //  resultvalid.AddToModelState(this.ModelState);
                    return Json(new StandardResultModel { ErrorCode = "420", IsSuccess = false, Errors = resultvalid.Errors });
                }
                zone.AgencyName = string.Empty;
                zone.StatusString = string.Empty;
                zone.CollectorName = string.Empty;
                var result = await _masterData.UpdateZone(zone);
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }
        }

        #region Activities
        public async Task<ActionResult> Getactivities()
        {
            try
            {
                var models = await _collect.Getctivities();
                return Json(new { data = models });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Models.Collects.Activity>() });
            }
        }
        public async Task<IActionResult> CreateactivityForm()
        {
            try
            {
                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
                return PartialView("Activity/CreateactivityForm", new Models.Collects.Activity());
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                ViewBag.Message = "Erreur survenue";
                return PartialView("Activity/CreateactivityForm");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateActivity(FileActivityImage obj)
        {
            try
            {

                Models.Collects.Activity activity = new();

                try
                {
                    activity = JsonConvert.DeserializeObject<Models.Collects.Activity>(obj.activity);
                }

                catch (JsonException ex)
                {
                    // Gérer l'erreur de désérialisation ici
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Données invalides." });
                }

                ValidationResult resultvalid = await _ActivityValidator.ValidateAsync(activity);
                if (!resultvalid.IsValid)
                {
                    return Json(new StandardResultModel { ErrorCode = "420", IsSuccess = false, Errors = resultvalid.Errors });
                }


                activity.CreateBy = User.Identity.Name;
                activity.UpdateBy = string.Empty; activity.Statut = string.Empty;
                activity.AmountString = string.Empty;
                activity.StartDate = DateTime.ParseExact(activity.StartDateString, "dd/MM/yyyy", null);
                activity.EndDate = DateTime.Now;
                activity.StartDate = DateTime.Now;
                activity.Photourl = string.Empty;
                //activity.PaymentCount = 1;
                if (activity.IsTontine)
                {
                    activity.EndDate = DateTime.ParseExact(activity.EndDateString, "dd/MM/yyyy", null);
                    if (activity.MemberCount < 1) { return Json(new StandardResultModel { IsSuccess = false, Message = "Nombre adhérent est obligatoire." }); }
                }
                else
                {
                    if (activity.PaymentCount < 1) { return Json(new StandardResultModel { IsSuccess = false, Message = "Nombre paiement est obligatoire." }); }
                    if (!activity.IsPeriodic)
                    {
                        activity.EndDate = DateTime.ParseExact(activity.EndDateString, "dd/MM/yyyy", null);
                        if (activity.StartDate > activity.EndDate)
                        {
                            return Json(new StandardResultModel { IsSuccess = false, Message = "La date de fin doit être supérieur à la date de début." });
                        }
                    }


                }

                if (obj.file == null) //*********** Photo
                {
                    string filePath = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/Images/ContentBuridaCollect.jpg"}"; //** Photo par défaut
                    byte[] decodedFromBase64 = Convert.FromBase64String(Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath)));
                    activity.Photo = decodedFromBase64;
                    activity.Photourl = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(activity.Photo));
                }
                else
                {
                    using var ms = new MemoryStream();
                    obj.file.CopyTo(ms);
                    var fileBytes = ms.ToArray();
                    activity.Photo = fileBytes;
                    activity.Photourl = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(activity.Photo));
                }

                var result = await _collect.CreateActivity(activity);
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditActivForm(Guid id)
        {
            try
            {
                var model = await _collect.GetSingleActivity(id);
                ViewBag.id = id;
                ViewBag.isperiodic = model.IsPeriodic;
                ViewBag.isTontine = model.IsTontine;
                ViewBag.ImgUrl = string.Empty;
                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
                if (model == null) { ViewBag.Message = "Cette activité n'existe pas."; }
                ViewBag.Activity = model;

                if (model != null && model.Photo != null)
                {
                    //ViewBag.ImgUrl = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(model.Photo));
                    ViewBag.ImgUrl = model.Photourl;
                }

                return PartialView("Activity/Edit", model);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                ViewBag.Message = "Erreur survenue";
                return PartialView("Activity/Edit");
            }

        }
        [HttpPost]
        public async Task<IActionResult> UpdateActivity(FileActivityImage obj)
        {
            try
            {
                Models.Collects.Activity activity = new();

                try
                {
                    activity = JsonConvert.DeserializeObject<Models.Collects.Activity>(obj.activity);
                }
               
                catch (JsonException ex)
                {
                    // Gérer l'erreur de désérialisation ici
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Données invalides." });
                }

                ValidationResult resultvalid = await _ActivityValidator.ValidateAsync(activity);
                if (!resultvalid.IsValid)
                {
                    return Json(new StandardResultModel { ErrorCode = "420", IsSuccess = false, Errors = resultvalid.Errors });
                }


                activity.UpdateBy = User.Identity.Name;
                activity.CreateBy = string.Empty;
                activity.AmountString = string.Empty;
                activity.StartDate = DateTime.ParseExact(activity.StartDateString, "dd/MM/yyyy", null);
                activity.EndDate = DateTime.ParseExact(activity.EndDateString, "dd/MM/yyyy", null);
                activity.Statut = string.Empty;
                activity.Photourl = string.Empty;
                activity.PaymentCount = 1;


                if (activity.IsTontine)
                {
                    activity.EndDate = DateTime.ParseExact(activity.EndDateString, "dd/MM/yyyy", null);
                    if (activity.MemberCount < 1) { return Json(new StandardResultModel { IsSuccess = false, Message = "Nombre adhérent est obligatoire." }); }
                }
                else
                {
                    if (activity.PaymentCount < 1) { return Json(new StandardResultModel { IsSuccess = false, Message = "Nombre paiement est obligatoire." }); }
                    if (!activity.IsPeriodic)
                    {
                        activity.EndDate = DateTime.ParseExact(activity.EndDateString, "dd/MM/yyyy", null);
                        if (activity.StartDate > activity.EndDate)
                        {
                            return Json(new StandardResultModel { IsSuccess = false, Message = "La date de fin doit être supérieur à la date de début." });
                        }
                    }
                }

                if (activity.Isactive)
                {
                    if (activity.EndDate < DateTime.Now)
                    {
                        return Json(new StandardResultModel { IsSuccess = false, Message = "Cette activité est expirée." });
                    }

                }


                if (obj.file != null && obj.file.Length > 0) //*********** Photo
                {
                    using var ms = new MemoryStream();
                    obj.file.CopyTo(ms);
                    var fileBytes = ms.ToArray();
                    activity.Photo = fileBytes;
                    activity.Photourl = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(activity.Photo));
                }


                var result = await _collect.UpdateActivity(activity);
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue." });
            }
        }

        public async Task<IActionResult> GetActivityMembers(Guid id)
        {
            try
            {
                var res = await _imember.GetActivityMembers(id);

                return Json(new { data = res });

            } //*** End Try *****
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Models.Member>() });
            }
        }

        public async Task<ActionResult> GetAllMembers(Guid activityid)
        {
            try
            {
                var members = await _imember.GetNotAffiliatedMembers(activityid);
                return Json(members);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new List<Models.Member>());
            }
        }

        public async Task<ActionResult<StandardResultModel>> AffiliationMembers(string activity, string[] tablememb)
        {
            try
            {

                if (tablememb.Length < 1)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Sélectionner au moins un adhérent." });
                }

                var activitymd = JsonConvert.DeserializeObject<Models.Collects.Activity>(activity);
                List<string> myList = tablememb.ToList();
                List<Models.Members.MemberActivity> membactiv = new();
                List<Models.Members.CollectCycleMember> cyclMembers = new();

                for (int i = 0; i < tablememb.Length; i++)
                {
                    var md = new Models.Members.MemberActivity { Memberid = Guid.Parse(tablememb[i]), ActivityId = activitymd.ActivityId };
                    membactiv.Add(md);
                }

                cyclMembers = membactiv.Select(c => new Models.Members.CollectCycleMember
                {
                    ActivityId = c.ActivityId,
                    Memberid = c.Memberid,
                    Name = activitymd.Name,
                    IsTontine = activitymd.IsTontine,
                    Stake = activitymd.Amount,
                    Negociatedcomission = 0,
                    Cycledaycount = activitymd.IsTontine is true ? activitymd.MemberCount : activitymd.PaymentCount,
                    Isclosed = false
                }).ToList();



                var result = await _imember.CreateMemActivityMulti(cyclMembers);

                return Json(new StandardResultModel { IsSuccess = result.IsSuccess, Message = result.Message });

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMemActivityMulti(string membertodelete, Guid activityid)
        {
            try
            {
                var memberslist = JsonConvert.DeserializeObject<List<Models.Member>>(membertodelete);
                var model = memberslist.Select(e => new Models.Members.MemberActivity
                {
                    ActivityId = activityid,
                    Memberid = e.Memberid
                }).ToList();

                var res = await _imember.DeleteMemActivityMulti(model);
                return Json(new StandardResultModel { IsSuccess = res.IsSuccess, Message = res.Message });

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }

        #endregion
        #region Import file Zone to creation
        private static StandardResultModel VerifyGuidValue(FileSetting fileObj)
        {
            try
            {
                var listcollectors = JsonConvert.DeserializeObject<List<GuidMd>>(fileObj.Zones);
                bool val = true;

                var coll = listcollectors.Where(e => !Guid.TryParse(e.Agencyid, out _)).FirstOrDefault();

                if (coll != null)
                {
                    return new StandardResultModel { IsSuccess = false, Message = $"Vérifier l'agence de {coll.Name}" };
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
        public async Task<IActionResult> UploadFileZone(FileSetting fileObj)
        {
            try
            {
                var result = VerifyGuidValue(fileObj);

                if (!result.IsSuccess)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = result.Message });
                }

                var listznes = JsonConvert.DeserializeObject<List<Models.Zone>>(fileObj.Zones);

                if (listznes.Count < 1)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Vérifier le contenu du fichier." });
                }

                var IsSave = await SaveLocationsCSVFile(listznes);

                if (IsSave.IsSuccess)
                {
                    return Json(new StandardResultModel { IsSuccess = true, Message = "Zones enregistrées." });
                }

                return Json(new StandardResultModel { IsSuccess = false, Message = IsSave.Message });

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }

        }
        private async Task<StandardResultModel> SaveLocationsCSVFile(List<Models.Zone> znes)
        {
            try
            {


                if (znes.Any())
                {
                    var test = znes.Distinct().ToList();
                    //***** Vérifier les Tpe**
                    foreach (var item in test)
                    {

                        if (item.Name == null)
                        { return new StandardResultModel { IsSuccess = false, Message = $"Renseigner correstement les valeurs." }; }

                    }

                    var model = new ZoneposMulti
                    {
                        Zones = test
                    };
                    var rescreate = await _masterData.CreateZoneMulti(model);

                    return new StandardResultModel { IsSuccess = rescreate.IsSuccess, Message = rescreate.Message };


                }
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" };

            }
        }

        // File CSV Template
        public async Task<IActionResult> DownloadCSVFile()
        {

            string filePath = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/TemplateFilelist/ListeZoneTemplate.csv"}";
            string tempFile = Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath));
            byte[] decodedFromBase64 = Convert.FromBase64String(tempFile);
            return File(decodedFromBase64, "text/csv", "ListeZoneTemplate.csv");

        }
        #endregion
    }
}
