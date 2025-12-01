using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class LocationController : Controller
    {
        private readonly Icollector _icollector;
        private readonly IMasterData _masterData;
        public LocationController(Icollector icollector, IMasterData masterData)
        {
            _icollector = icollector;
            _masterData = masterData;
        }
        // GET: LocationController
        public ActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> GetAllLocations(int parentid)
        {
            try
            {
               var locations = await _masterData.GetLocations(parentid);         

                return Json(new { data = locations });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<LocationMd>() });
            }
        }


        //******************* Get zones by agency  *******************//
        public async Task<IActionResult> GetZoneByAgency(Guid agencyid)
        {
            try
            {

                var result = await _masterData.GetZoneByAgency(agencyid);
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new List<Models.Zone>());
            }

        }
        
        //******************* Get agency by Location *******************//
        public async Task<IActionResult> GetAgencyByLocation(Guid Locationid)
        {
            List<Agency> agency = new List<Agency>();
            try
            {

                var result = await _masterData.GetAgencyByLocation(Locationid);

                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(agency);
            }

        }

        // GET: LocationController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSiege([FromForm] Siege location)
        {
            try
            {
                var md = new LocationMd
                {
                    Createdby = User.Identity.Name,
                    Parentid = 0,
                    Datecreation = location.Datecreation,
                    Dateupdate = location.Dateupdate,
                    Locationid = location.Locationid,
                    Name = location.Name, 
                    Updateby = string.Empty,
                };

                var res = await _masterData.CreateLocation(md);

                return Json(res);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }

        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateLocation([FromForm] LocationMd location)
        {
            try
            {
                location.Createdby = User.Identity.Name;
                location.Updateby = string.Empty;
                var res = await _masterData.CreateLocation(location);

                return Json(res);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }

        }

        // Update Location 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSiege([FromForm] Siege location)
        {
            try
            {
                var md = new LocationMd
                {
                    Parentid = 0,
                    Updateby = User.Identity.Name,
                    Createdby = string.Empty, Datecreation = DateTime.Now, Dateupdate = DateTime.Now, 
                    Locationid = location.Locationid,
                    Name = location.Name
                };
                var result = await _masterData.UpdateLocation(md);
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }
        
        // Update Location 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateLocation([FromForm] LocationMd location)
        {
            try
            {
                location.Updateby = User.Identity.Name;
                location.Createdby = User.Identity.Name;
                var result = await _masterData.UpdateLocation(location);
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadFileLocations(FileSetting fileObj)
        {
            try
            {
                var newtest = new StandardResultModel();
                var listlocations = JsonConvert.DeserializeObject<List<LocationMd>>(fileObj.Locations);

                if (listlocations.Count < 1)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Vérifier le contenu du fichier." });
                }

                var IsSave = await SaveLocationsCSVFile(listlocations);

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
        private async Task<StandardResultModel> SaveLocationsCSVFile(List<LocationMd> members)
        {
            try
            {


                if (members.Any())
                {
                    var test = members.Distinct().ToList();
                    //***** Vérifier les Tpe**
                    foreach (var item in test)
                    {

                        if (item.Name == null )
                        { return new StandardResultModel { IsSuccess = false, Message = $"Renseigner correstement les valeurs." }; }

                    }

                    var model = new LocationposMulti
                    {
                        Locations = test
                    };
                    var rescreate = await _masterData.CreateLocationMulti(model);
                  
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

            string filePath = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/TemplateFilelist/ListeLocationTemplate.csv"}";
            string tempFile = Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath));
            byte[] decodedFromBase64 = Convert.FromBase64String(tempFile);
            return File(decodedFromBase64, "text/csv", "ListeLocationTemplate.csv");

        }

    }
}
