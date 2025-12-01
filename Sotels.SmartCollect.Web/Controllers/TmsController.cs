
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Sotels.SmartCollect.Web.Const;
using Sotels.SmartCollect.Web.Db;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Models.Tms;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class TmsController : Controller
    {
        private readonly sc_collectorContext _context;
        private readonly IMasterData _masterData;
        private readonly ITmsServices _tmsServices;
        private readonly ILogger<TmsController> _logger;
        private readonly ColorsSettings _colorsSettings;
        public TmsController(sc_collectorContext context, IOptions<ColorsSettings> colorsSettings, ILogger<TmsController> logger, IMasterData masterData, ITmsServices tmsServices)
        {
            _logger = logger;
            _context = context;
            _colorsSettings = colorsSettings.Value;
            _masterData = masterData;
            _tmsServices = tmsServices;
        }
        // GET: TmsController
        public async Task<IActionResult> ListPos()
        {
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;

            ViewBag.ExistMail = false;
            ViewBag.userMail = ""; ViewBag.PassExpired = false;
            ViewBag.messagpasexpired = "";
            ViewBag.PassExpiredColor = "alert-warning";
            ViewBag.TmsOpen = "show"; ViewBag.ListedesTPEActive = "active";
            ViewBag.ExistLocation = false;
            ViewBag.ExistUserAgency = false;

            List<LocationMd> locations = new();
            List<Agency> agencies = new();
            locations = await _masterData.GetLocations(1);

            var user = await _context.Employee.FirstOrDefaultAsync(e => e.Login == User.Identity.Name);


            ViewBag.PosStatus = new SelectList(await _tmsServices.GetStatusPos(), "Value", "Value");
            ViewBag.Agency = new SelectList(agencies, "Agencyid", "Name");
            ViewBag.Location = new SelectList(locations, "Locationid", "Name");

            return View("ListPos");
        }

        public async Task<IActionResult> CreatePosForm()
        {
            try
            {
                var status = await _tmsServices.GetStatusPos();

                var horsService = status.FirstOrDefault(e => e.StatusPosCode.Equals(StatusPosCode.HorsService));
                ViewBag.Locationstatuscode = horsService.StatusPosCode; ViewBag.LocationstatuName = horsService.Value;
                ViewBag.Locationstatus = new SelectList(status, "StatusPosCode", "Value");
                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
                var md = new PosMd { StatusPosCode = horsService.StatusPosCode };
                return PartialView("Create", md);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return PartialView("Create", new PosMd());
            }


        }
        //******************* Get agency by Location for agent form *******************//
        public async Task<IActionResult> GetAgencyByLocation(Guid Locationid)
        {
            try
            {
                var result = await _masterData.GetAgencyByLocation(Locationid);

                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new List<Agency>());
            }

        }

        public async Task<IActionResult> FilterPos(string tpenumberid, bool isactivedate, string dateDebut, string dateFin, Guid locationid, Guid agencyid)
        {

            try
            {

                var spdbut = dateDebut.Split('/');
                var spdfin = dateFin.Split('/');

                var t1 = $" {spdbut[1]}/{spdbut[0]}/{spdbut[2]}";
                var t2 = $" {spdfin[1]}/{spdfin[0]}/{spdfin[2]}";


                DateTime Datedebut = Convert.ToDateTime(t1);
                DateTime Datefin = Convert.ToDateTime(t2);



                ModelSearchStats modelSearchStats = new ModelSearchStats
                {
                    datedebut = Datedebut,
                    datefin = Datefin,
                    LocationId = locationid,
                    AgencyId = agencyid,
                    SerachByDate = isactivedate,
                    SerialNumber = tpenumberid ?? string.Empty,
                    Login = string.Empty,
                    Gameevntid = Guid.Empty,
                     Vendorid = Guid.Empty
                };
                var listpos = await _masterData.GetAllAgentAgencyTpe(modelSearchStats);
                return Json(listpos);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new List<Models.LocationAgencyTpe>());

            }
        }

        //********* Create TPE *******************************//
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTPE([FromForm] PosMd pos)
        {
            try
            {
             
                pos.Createdby = User.Identity.Name;
                pos.Datecreation = DateTime.Now;
                var result = await _tmsServices.CreatePos(pos);
                return Json(result);

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return BadRequest(ModelState);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditTpeForm(string id)
        {
            try
            {
                ViewBag.Locationstatus = new SelectList(await _tmsServices.GetStatusPos(), "StatusPosCode", "Value");
                var agenttpe = await _tmsServices.GetSinglePos(id);
                ViewBag.Serialnumber = agenttpe.Serialnumber;
                agenttpe.CodeForStatus = agenttpe.StatusPosCode;
                ViewBag.Posid = id;
                ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
                return PartialView("EditPos", agenttpe);

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return BadRequest(ModelState);
            }
        }

        [HttpPut]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTPE([FromForm] PosMd agenttpe)
        {
            try
            {
                string descrip = "Modification sur le POS";

                if (agenttpe.CodeForStatus != agenttpe.StatusPosCode)
                {
                    descrip = $"Le statut du terminal est maintenant '{agenttpe.LocationLabel}'";
                }

                agenttpe.Action = descrip;
                agenttpe.Updateby = User.Identity.Name;
                agenttpe.Dateupdate = DateTime.Now;
                var result = await _tmsServices.UpdatePos(agenttpe);

                return Json(new StandardResultModel { IsSuccess = result.IsSuccess, Message = result.Message });


            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }

        public async Task<IActionResult> AffectationTPE()
        {

            ViewBag.ExistMail = false;
            ViewBag.userMail = "";
            ViewBag.PassExpired = false;
            ViewBag.messagpasexpired = "";
            ViewBag.PassExpiredColor = "alert-warning";
            ViewBag.TmsOpen = "show"; ViewBag.AffecTPEActive = "active";
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;
            ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
            return View("AffectationTPE");
        }

        public async Task<ActionResult> GetAllAgencies()
        {
            List<Agency> agencies = new List<Agency>();
            try
            {

                var models = await _masterData.GetAgencies();

                return Json(new { data = models });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = agencies });
            }
        }

        public async Task<ActionResult> GetAllLocations()
        {
            List<LocationMd> locat = new();
            try
            {

                var models = await _masterData.GetLocations(1);

                return Json(new { data = models });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = locat });
            }
        }

        [HttpGet]
        public async Task<IActionResult> LocationEditForm(Guid id)
        {

            var location1 = await _masterData.GetSingleLocationAsync(id);
            ViewBag.Name = location1.Name;
            ViewBag.locationid = location1.Locationid;
            ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
            return PartialView("EditLocation", location1);
        }

        [HttpGet]
        public async Task<IActionResult> AgencyEditForm(Guid id)
        {
            ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
            var agency = await _masterData.GetSingleAgency(id);
            ViewBag.Name = agency.Name;
            ViewBag.agencyid = agency.Agencyid;
            ViewBag.locationid = agency.Locationid;
            return PartialView("EditAgency", agency);
        }

        [HttpGet]
        public async Task<IActionResult> ZoneEditForm(string id)
        {
            var zone = await _masterData.GetSingleZone(id);
            ViewBag.Name = zone.Name;
            ViewBag.ModalHeaderColor = _colorsSettings.ModalHeaderColor;
            ViewBag.zonecode = zone.Zonecode;
            ViewBag.agencyid = zone.Agencyid;
            return PartialView("ZoneEditForm", zone);
        }
        public async Task<ActionResult> GetAllAgencyTpe(Guid id)
        {
            try
            {
                var listpos = await _masterData.GetLocationPosNotAffiliated(id);

                return Json(listpos);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new List<PosMd>());
            }
        }

        public async Task<ActionResult> GetAgencyPosNotAfflied(string id)
        {
            try
            {
                var listpos = await _masterData.GetAgencyPosNotAfflied(id);

                return Json(listpos);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new List<PosMd>());
            }
        }

        public async Task<IActionResult> GetListAgentPos(Guid id)
        {
            try
            {
                var res = await _masterData.GetListLocationPos(id);
                var t = res.ToList();

                return Json(new { data = t });

            } //*** End Try *****
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<PosMd>() });
            }
        }

        public async Task<IActionResult> GetListAgencyPos(Guid id)
        {
            try
            {
                var res = await _masterData.GetListAgencyPos(id);
                var t = res.ToList();

                return Json(new { data = t });

            } //*** End Try *****
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<PosMd>() });
            }
        }

        public async Task<IActionResult> GetListZonePos(string id)
        {
            try
            {
                var res = await _masterData.GetListZonePos(id);
                var t = res.ToList();

                return Json(new { data = t });

            } //*** End Try *****
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<PosMd>() });
            }
        }

        public async Task<ActionResult> GetAllTpe()
        {
            try
            {
                var tpes = await _tmsServices.GetListPos();
                return Json(tpes);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new List<PosMd>());
            }
        }




        [HttpPost]
        public async Task<IActionResult> DeleteLocationPos([FromBody] DeleteCollectorPosRequest request)
        {
            try
            {
                if (request.Tpetodelete == null || !request.Tpetodelete.Any())
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Aucun TPE sélectionné" });
                }


                var model = request.Tpetodelete.Select(e => new LocationposMd
                {
                    Posid = e.Code,
                    CreateBy = User.Identity.Name,                 
                    Locationcid = request.LocationId,
                    Locationcode = string.Empty
                }).ToList();

                var res = await _masterData.DeleteLocationpos(model);


                if (res.IsSuccess)
                {
                    PoshistoryMd poshistory = new PoshistoryMd
                    {
                        Serialnumber = string.Empty,
                        DateactionString = string.Empty,
                        Description = string.Empty,
                        PosCodeList = new List<string>(),
                        Posid = string.Empty,
                        Dateaction = DateTime.Now,
                        SerialNumberList = request.Tpetodelete.Select(e => e.Serialnumber).ToList(),
                        Poshistoryid = Guid.NewGuid(),
                        Username = User.Identity.Name,
                        Action = $"Suppression d'un  POS dans {request.LocationName}"
                    };
                    await _tmsServices.CreatePoshistory(poshistory);
                }

                return Json(res);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }





        [HttpPost]
        public async Task<IActionResult> DeleteAgencypos(string tpetodelete, string agencyName, string posid, Guid id, Guid locatid)
        {
            try
            {
                var tpelist = JsonConvert.DeserializeObject<List<LocationTpeToUpload>>(tpetodelete);

                var model = tpelist.Select(e => new Agencypos
                {
                    Posid = e.Code,
                    Createdby = string.Empty,
                    Datecreation = DateTime.Now,
                    Dateupdate = DateTime.Now,
                    Updateby = string.Empty,
                    Agencyid = id,
                    Locationid = locatid
                }).ToList();

                var res = await _masterData.DeleteAgencypos(model);
                if (res.IsSuccess)
                {
                    var poshistory = new PoshistoryMd
                    {
                        Posid = string.Empty,
                        Serialnumber = string.Empty,
                        SerialNumberList = tpelist.Select(e => e.Serialnumber).ToList(),
                        Dateaction = DateTime.Now,
                        Poshistoryid = Guid.NewGuid(),
                        DateactionString = string.Empty,
                        Description = string.Empty,
                        PosCodeList = new List<string>(),
                        Username = User.Identity.Name,
                        Action = $"Suppression de POS dans {agencyName}"
                    };
                    await _tmsServices.CreatePoshistory(poshistory);
                }

                return Json(res);

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }


  #region Importation TPE
     

public async Task<IActionResult> UploadFileTPE([FromBody] JsonElement data)
    {
        try
        {
            // ✅ Extraire la valeur "datatosave" correctement
            if (!data.TryGetProperty("datatosave", out JsonElement datatosaveElement))
            {
                return Json(new TpeCreationResult { IsSuccess = false, ErrorMessage = "Donnée invalide." });
            }

            string datatosave = datatosaveElement.GetString();

            var tpelist = JsonConvert.DeserializeObject<List<PosMd>>(datatosave);

            var IsSave = await ReadCSVFile(tpelist);

            if (IsSave.IsSuccess)
            {
                return Json(new TpeCreationResult { IsSuccess = true, ResultCode = "200", ErrorMessage = "Tpe créée" });
            }

            return Json(new TpeCreationResult { IsSuccess = false, ResultCode = IsSave.ResultCode, ErrorMessage = IsSave.ErrorMessage });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex.ToString());
            return Json(new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue." });
        }
    }

    private async Task<TpeCreationResult> ReadCSVFile(List<PosMd> tpes)
        {
            try
            {


                MultiPos multiPos = new MultiPos { Createdby = User.Identity.Name };
                var res = new TpeCreationResult();

                if (tpes.Any())
                {
                    var test = tpes.Distinct().ToList();
                    var t = test.FirstOrDefault(e => e.Serialnumber == null || e.Serialnumber == string.Empty);
                    if (t != null)
                    {
                        return new TpeCreationResult { IsSuccess = false, ErrorMessage = "Renseigner correctement les informations." };
                    }
                    multiPos.Pos = test.Select(tpe => new PosMd
                    {
                        Createdby = User.Identity.Name,
                        Description = string.Empty,
                        Datecreation = DateTime.Now,
                         Action = string.Empty,                          
                        Imei = tpe.Imei,
                        StatusPosCode = tpe.StatusPosCode,
                        Serialnumber = tpe.Serialnumber
                    }).ToList();



                    var result = await _tmsServices.CreateMultiPos(multiPos);


                    if (!result.IsSuccess) { return new TpeCreationResult { ResultCode = result.ResultCode, IsSuccess = false, ErrorMessage = result.Message }; };

                }
                return new TpeCreationResult { IsSuccess = true, ErrorMessage = "ok création tpe." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue." };

            }
        }

        #endregion

        #region Affiliation / Dissociation tpe for Location
        public async Task<ActionResult<TpeCreationResult>> AffiliationPosLocation(string locationName, Guid locationid, string[] tabletpe, string locationcode)
        {
            try
            {

                if (tabletpe.Length < 1)
                {
                    return Json(new TpeCreationResult { IsSuccess = false, ErrorMessage = "Sélectionner au moins un terminal." });
                }

                var newtest = new TpeCreationResult();
                List<Models.LocationposMd> locationpos = new();

                LocationposMulti locationposMulti = new LocationposMulti
                {
                    CreateBy = User.Identity.Name,
                    Locationcid = locationid,
                     Locations = new List<LocationMd>()
                };

                for (int i = 0; i < tabletpe.Length; i++)
                {

                    var model = new Models.LocationposMd { Locationcode = string.Empty, CreateBy = User.Identity.Name, Locationcid = locationid, Posid = tabletpe[i] };
                    locationpos.Add(model);

                }
                locationposMulti.Locationpos = locationpos;
                var result = await _masterData.CreateLocationposMulti(locationposMulti);

                if (result.IsSuccess)
                {
                    PoshistoryMd poshistory = new PoshistoryMd
                    {
                        Serialnumber = tabletpe.ToString(),
                        PosCodeList = locationpos.Select(e => e.Posid).ToList(),
                        Dateaction = DateTime.Now,
                        Poshistoryid = Guid.NewGuid(),
                        Description = string.Empty,
                        DateactionString = string.Empty,
                        Posid = string.Empty,
                        SerialNumberList = new List<string>(),
                        Username = User.Identity.Name,
                        Action = $"Affiliation de terminal à {locationName}"
                    };
                    await _tmsServices.CreatePoshistory(poshistory);
                }

                return Json(new TpeCreationResult
                {
                    IsSuccess = result.IsSuccess,
                    ResultCode = "200",
                    ErrorMessage = result.Message
                });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" };
            }

        }
        public async Task<IActionResult> UploadFileLocationTPE(UploadAgentDocFiles fileObj)
        {

            try
            {
                var newtest = new TpeCreationResult();
                var location = JsonConvert.DeserializeObject<LocationMd>(fileObj.Location);
                var listpos = JsonConvert.DeserializeObject<List<LocationTpeToUpload>>(fileObj.PosList);

                if (listpos.Count < 1)
                {
                    return Json(new TpeCreationResult { IsSuccess = false, ErrorMessage = "Vérifier le contenu du fichier." });
                }

                var IsSave = await SavePosLocationCSVFile(listpos, location);

                if (!IsSave.IsSuccess)
                {
                    return Json(new TpeCreationResult { IsSuccess = IsSave.IsSuccess, ErrorMessage = IsSave.ErrorMessage });
                }
                newtest = new TpeCreationResult
                {
                    IsSuccess = IsSave.IsSuccess,
                    ResultCode = "200",
                    ErrorMessage = IsSave.ErrorMessage
                };
                return Json(newtest);

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue." });
            }
        }


        private async Task<TpeCreationResult> SavePosLocationCSVFile(List<LocationTpeToUpload> tpes, LocationMd location)
        {
            try
            {
                ModelSearchStats modelSearchStats = new ModelSearchStats
                {
                    LocationId = Guid.Empty,
                    AgencyId = Guid.Empty,
                    Vendorid = Guid.Empty
                };

                var res = new TpeCreationResult();

                if (tpes.Any())
                {
                    //***** Vérifier les Tpe**

                    List<string> ltpe = tpes.Select(e => e.Code).Distinct().ToList();
                    var test = tpes.Distinct().ToList();


                    foreach (var item in test)
                    {
                        if (item.Code == string.Empty || item.Serialnumber == string.Empty || item.Code == null || item.Serialnumber == null)
                        { return new TpeCreationResult { PosSN = item.Serialnumber, IsSuccess = false, ErrorMessage = $"Renseigner correstement les valeurs." }; }

                    }

                    LocationposMulti locationposMulti = new LocationposMulti
                    {
                        CreateBy = User.Identity.Name,
                        Locationcid = location.Locationid,
                        Locationpos = test.Select(tpe => new Models.LocationposMd
                        {
                            CreateBy = User.Identity.Name,
                            Locationcid = location.Locationid,
                            Posid = tpe.Code
                        }).ToList()
                    };

                    var result = await _masterData.CreateLocationposMulti(locationposMulti);

                    return new TpeCreationResult
                    {

                        IsSuccess = result.IsSuccess,
                        ErrorMessage = result.Message
                    }; ;

                }
                return new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" };

            }

        }
        #endregion

        #region Affiliation / Dissociation tpe for Zone
        public async Task<ActionResult<TpeCreationResult>> AffiliationPosZone(string zoneName, string zonecode, Guid agencyid, string[] tabletpe)
        {
            try
            {
                if (tabletpe.Length < 1)
                {
                    return Json(new TpeCreationResult { IsSuccess = false, ErrorMessage = "Sélectionner au moins un terminal." });
                }

                var newtest = new TpeCreationResult();
                List<Models.Zonepos> zonepos = new();
                var model = new ZoneposMulti
                {
                    ZoneName = zoneName,
                    ZoneCode = zonecode,
                    Zones = new List<Models.Zone>(), 
                    Agencyid = agencyid,
                    Createdby = User.Identity.Name
                };

                for (int i = 0; i < tabletpe.Length; i++)
                {

                    var md = new Models.Zonepos
                    {
                        Agencyid = agencyid,
                        Createdby = string.Empty,
                        Datecreation = DateTime.Now,
                        Dateupdate = DateTime.Now,
                        Serialnumber = string.Empty, 
                        Updateby = string.Empty,
                        Zonecode = string.Empty,
                        Posid = tabletpe[i]
                    };
                    zonepos.Add(md);
                }

                model.Zonepos = zonepos;
                var result = await _masterData.CreateZoneposmulti(model);

                if (result.IsSuccess)
                {
                    var poshistory = new PoshistoryMd
                    {
                        Serialnumber = tabletpe.ToString(),
                        PosCodeList = zonepos.Select(e => e.Posid).ToList(),
                        Dateaction = DateTime.Now, 
                        Poshistoryid = Guid.NewGuid(),
                        DateactionString = string.Empty,
                        Description = string.Empty,
                        Posid = string.Empty,
                        SerialNumberList = new List<string>(),
                        Username = User.Identity.Name,
                        Action = $"Affiliation de terminal à {zoneName}"
                    };
                    await _tmsServices.CreatePoshistory(poshistory);
                }


                return Json(new TpeCreationResult
                {
                    IsSuccess = result.IsSuccess,
                    ResultCode = "200",
                    ErrorMessage = result.Message

                });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" };
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteZonepos(string tpetodelete, string zoneName, string posid, string zoncode, Guid agencyid)
        {
            try
            {
                var tpelist = JsonConvert.DeserializeObject<List<LocationTpeToUpload>>(tpetodelete);

                var model = tpelist.Select(e => new Zonepos
                {
                    Posid = e.Code,
                    Agencyid = agencyid,
                    Zonecode = zoncode,
                    Createdby = string.Empty,
                    Datecreation = DateTime.Now,
                    Dateupdate = DateTime.Now,
                    Serialnumber = string.Empty,
                    Updateby = string.Empty
                }).ToList();

                var res = await _masterData.DeleteZonepos(model);
                if (res.IsSuccess)
                {
                    var poshistory = new PoshistoryMd
                    {
                        Posid = string.Empty,
                        Serialnumber = string.Empty,
                        Description = string.Empty,
                        DateactionString = string.Empty, 
                        PosCodeList = new List<string>(),
                        SerialNumberList = tpelist.Select(e => e.Serialnumber).ToList(),
                        Dateaction = DateTime.Now,
                        Poshistoryid = Guid.NewGuid(),
                        Username = User.Identity.Name,
                        Action = $"Suppression de POS dans {zoneName}"
                    };
                    await _tmsServices.CreatePoshistory(poshistory);
                }

                return Json(res);

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadFileZoneTPE(UploadAgentDocFiles fileObj)
        {

            try
            {
                var newtest = new TpeCreationResult();
                var zone = JsonConvert.DeserializeObject<Models.Zone>(fileObj.Zone);
                var listpos = JsonConvert.DeserializeObject<List<LocationTpeToUpload>>(fileObj.PosList);

                if (listpos.Count < 1)
                {
                    return Json(new TpeCreationResult { IsSuccess = false, ErrorMessage = "Vérifier le contenu du fichier." });
                }
                var res = new TpeCreationResult();

                // charger les données

                var IsSave = await SavePosZoneCSVFile(listpos, zone);

                if (IsSave.IsSuccess)
                {
                    newtest = new TpeCreationResult
                    {
                        IsSuccess = true,
                        ResultCode = "200",
                        ErrorMessage = "Tpe assigné",
                        pos = null
                    };
                    return Json(newtest);

                }
                res = new TpeCreationResult { IsSuccess = false, ResultCode = IsSave.ResultCode, ErrorMessage = IsSave.ErrorMessage };

                return Json(res);

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" });
            }
        }

        private async Task<TpeCreationResult> SavePosZoneCSVFile(List<LocationTpeToUpload> tpes, Models.Zone zone)
        {
            try
            {

                var res = new TpeCreationResult();

                if (tpes.Any())
                {
                    var test = tpes.Distinct().ToList();
                    //***** Vérifier les Tpe**
                    foreach (var item in test)
                    {

                        if (item.Code == string.Empty || item.Serialnumber == string.Empty || item.Code == null || item.Serialnumber == null)
                        { return new TpeCreationResult { PosSN = item.Serialnumber, IsSuccess = false, ErrorMessage = $"Renseigner correstement les valeurs." }; }

                    }


                    var model = new ZoneposMulti
                    { 
                        ZoneCode = zone.Zonecode,
                        Agencyid = zone.Agencyid,
                        Createdby = User.Identity.Name,
                         ZoneName = string.Empty,
                          Zones = new List<Models.Zone>(),
                        Zonepos = test.Select(tpe =>
                         new Models.Zonepos
                         {
                             Agencyid = zone.Agencyid,
                             Zonecode = zone.Zonecode, Createdby = User.Identity.Name,
                              Dateupdate = DateTime.Now,
                               Datecreation = DateTime.Now,
                                Serialnumber = string.Empty,
                                 Updateby = string.Empty,
                             Posid = tpe.Code
                         }
                          ).ToList()
                    };


                    var result = await _masterData.CreateZoneposmulti(model);

                    return new TpeCreationResult { IsSuccess = result.IsSuccess, ErrorMessage = result.Message };


                }
                return new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" };

            }
        }

        public async Task<ActionResult> GetZonePosNotAfflied(Guid collectorid)
        {
            try
            {
                var listpos = await _masterData.GetZonePosNotAfflied(collectorid);

                return Json(listpos);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new List<PosMd>());
            }
        }
        #endregion

        #region Affiliation / Dissociation tpe for Agency
        public async Task<ActionResult<TpeCreationResult>> AffiliationCposAgency(string agencyName, Guid agencyid, Guid locationid, string[] tabletpe)
        {
            try
            {
                if (tabletpe.Length < 1)
                {
                    return Json(new TpeCreationResult { IsSuccess = false, ErrorMessage = "Sélectionner au moins un terminal." });
                }

                var newtest = new TpeCreationResult();
                List<Models.Agencypos> agencypos = new();
                var model = new AgencyposMulti
                {
                    AgencyName = agencyName,
                    Agencyid = agencyid, Agencies = new List<Agency>(), 
                    Createdby = User.Identity.Name
                };

                for (int i = 0; i < tabletpe.Length; i++)
                {

                    var md = new Models.Agencypos {
                         Createdby = User.Identity.Name, Datecreation = DateTime.Now,
                         Dateupdate = DateTime.Now,    Updateby = string.Empty,
                        Agencyid = agencyid, Locationid = locationid, Posid = tabletpe[i] };
                    agencypos.Add(md);
                }

                model.Agencypos = agencypos;
                var result = await _masterData.CreateAgencyposmulti(model);

                if (result.IsSuccess)
                {
                    var poshistory = new PoshistoryMd
                    {
                        Serialnumber = tabletpe.ToString(),
                        PosCodeList = agencypos.Select(e => e.Posid).ToList(),
                        Dateaction = DateTime.Now,
                        Description = string.Empty,
                        DateactionString = string.Empty,
                        Posid = string.Empty,
                        SerialNumberList = new List<string>(), 
                        Poshistoryid = Guid.NewGuid(),
                        Username = User.Identity.Name,
                        Action = $"Affiliation de terminal à {agencyName}"
                    };
                    await _tmsServices.CreatePoshistory(poshistory);
                }


                return Json(new TpeCreationResult
                {
                    IsSuccess = result.IsSuccess,
                    ResultCode = "200",
                    ErrorMessage = result.Message

                });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" };
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadFileAgencyTPE(UploadAgentDocFiles fileObj)
        {

            try
            {
                var newtest = new TpeCreationResult();
                var agency = JsonConvert.DeserializeObject<Agency>(fileObj.Agency);
                var listpos = JsonConvert.DeserializeObject<List<LocationTpeToUpload>>(fileObj.PosList);

                if (listpos.Count < 1)
                {
                    return Json(new TpeCreationResult { IsSuccess = false, ErrorMessage = "Vérifier le contenu du fichier." });
                }
                var res = new TpeCreationResult();

                // charger les données

                var IsSave = await SavePosAgencyCSVFile(listpos, agency);

                if (IsSave.IsSuccess)
                {
                    newtest = new TpeCreationResult
                    {
                        IsSuccess = true,
                        ResultCode = "200",
                        ErrorMessage = "Tpe assigné",
                        pos = null
                    };
                    return Json(newtest);

                }
                res = new TpeCreationResult { IsSuccess = false, ResultCode = IsSave.ResultCode, ErrorMessage = IsSave.ErrorMessage };

                return Json(res);

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" });
            }
        }

        private async Task<TpeCreationResult> SavePosAgencyCSVFile(List<LocationTpeToUpload> tpes, Agency agency)
        {
            try
            {

                var res = new TpeCreationResult();

                if (tpes.Any())
                {
                    var test = tpes.Distinct().ToList();
                    //***** Vérifier les Tpe**
                    foreach (var item in test)
                    {

                        if (item.Code == string.Empty || item.Serialnumber == string.Empty || item.Code == null || item.Serialnumber == null)
                        { return new TpeCreationResult {  
                            PosSN = item.Serialnumber, IsSuccess = false, ErrorMessage = $"Renseigner correstement les valeurs." }; }

                    }

                    var model = new AgencyposMulti
                    {
                        Agencyid = agency.Agencyid,
                        Createdby = User.Identity.Name,
                         Agencies = new List<Agency>(),
                          AgencyName = string.Empty, 
                        Agencypos = test.Select(tpe =>
                         new Models.Agencypos
                         {
                             Agencyid = agency.Agencyid,
                             Locationid = agency.Locationid,
                             Posid = tpe.Code,
                              Createdby = User.Identity.Name,
                               Datecreation = DateTime.Now,
                                Dateupdate = DateTime.Now,
                                 Updateby = string.Empty
                         }
                          ).ToList()
                    };


                    var result = await _masterData.CreateAgencyposmulti(model);




                    return new TpeCreationResult { IsSuccess = result.IsSuccess, ErrorMessage = result.Message };


                }
                return new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" };

            }
        }


        #endregion

        #region Affiliation / Dissociation tpe for Collector
        public async Task<ActionResult<TpeCreationResult>> AffiliationPosCollector(string collectname, Guid collectorid, Guid agencyid, string[] tabletpe)
        {
            try
            {
                if (tabletpe.Length < 1)
                {
                    return Json(new TpeCreationResult { IsSuccess = false, ErrorMessage = "Sélectionner au moins un terminal." });
                }

                var newtest = new TpeCreationResult();
                List<Models.Tms.Collectorpos> collpos = new();
                var model = new CollectorposMulti
                {
                    CollectorName = collectname,
                    Collectorid = collectorid,
                    Agencyid = agencyid,
                    Createdby = User.Identity.Name
                };

                for (int i = 0; i < tabletpe.Length; i++)
                {

                    var md = new Models.Tms.Collectorpos
                    {
                        Agencyid = agencyid,
                        Createdby = string.Empty,
                        Datecreation = DateTime.Now,
                        Dateupdate = DateTime.Now,
                        Serialnumber = string.Empty,
                        Updateby = string.Empty,
                        Zonecode = string.Empty,
                        Collectorid = collectorid,
                        Posid = tabletpe[i]
                    };
                    collpos.Add(md);
                }

                model.collectorpos = collpos;
                var result = await _masterData.CreateCollectPosMulti(model);

                if (result.IsSuccess)
                {
                    var poshistory = new PoshistoryMd
                    {
                        Serialnumber = tabletpe.ToString(),
                        PosCodeList = collpos.Select(e => e.Posid).ToList(),
                        Dateaction = DateTime.Now,
                        Poshistoryid = Guid.NewGuid(),
                        DateactionString = string.Empty,
                        Description = string.Empty,
                        Posid = string.Empty,
                        SerialNumberList = new List<string>(),
                        Username = User.Identity.Name,
                        Action = $"Affiliation de terminal à {collectname}"
                    };
                    await _tmsServices.CreatePoshistory(poshistory);
                }


                return Json(new TpeCreationResult
                {
                    IsSuccess = result.IsSuccess,
                    ResultCode = "200",
                    ErrorMessage = result.Message

                });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new TpeCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue" };
            }
        }


        [HttpPost]
        public async Task<IActionResult> DeleteCollectorpos([FromBody] DeleteCollectorPosRequest request)
        {
            try
            {
                if (request.Tpetodelete == null || !request.Tpetodelete.Any())
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Aucun TPE sélectionné" });
                }

                var model = request.Tpetodelete.Select(e => new Collectorpos
                {
                    Posid = e.Code,
                    Collectorid = request.Collectorid,
                    Agencyid = Guid.Empty,
                    Createdby = string.Empty,
                    Datecreation = DateTime.Now,
                    Dateupdate = DateTime.Now,
                    Serialnumber = string.Empty,
                    Updateby = string.Empty,
                    Zonecode = string.Empty
                }).ToList();

                var res = await _masterData.DeleteCollectorpos(model);

                if (res.IsSuccess)
                {
                    var poshistory = new PoshistoryMd
                    {
                        SerialNumberList = request.Tpetodelete.Select(e => e.Serialnumber).ToList(),
                        Dateaction = DateTime.Now,
                        Poshistoryid = Guid.NewGuid(),
                        Username = User.Identity.Name,
                        DateactionString = string.Empty,
                        Description = string.Empty,
                        Posid = string.Empty,
                        Serialnumber = string.Empty,
                        PosCodeList = new List<string>(),
                        Action = $"Suppression de POS dans {request.Collectname}"
                    };
                    await _tmsServices.CreatePoshistory(poshistory);
                }

                return Json(res);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }



        #endregion

        // File CSV Template
        public async Task<IActionResult> DownloadCSVFile()
        {

            string filePath = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/TemplateFilelist/ListeTPE.csv"}";
            string tempFile = Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath));
            byte[] decodedFromBase64 = Convert.FromBase64String(tempFile);
            return File(decodedFromBase64, "text/csv", "ListTPETemplate.csv"); ;

        }
    }
}
