using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class AgencyController : Controller
    {
        private readonly Icollector _icollector;
        private readonly IMasterData _masterData;
        private readonly ColorsSettings _colorsSettings;
        public AgencyController(Icollector icollector, IOptions<ColorsSettings> colorsSettings, IMasterData masterData)
        {
            _icollector = icollector;
            _colorsSettings = colorsSettings.Value;
            _masterData = masterData;
        }
        // GET: AgencyController
        public async Task<ActionResult> GetAllAgencies()
        {
            try
            {
                var agencies = await _masterData.GetAgencies();


                return Json(new { data = agencies });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Agency>() });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAgency([FromForm] Agency agency)
        {
            try
            {
                agency.Updateby = User.Identity.Name;
                agency.Createdby = User.Identity.Name;
                agency.LocationName = string.Empty;
                var res = await _masterData.CreateAgency(agency);

                return Json(res);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }

        }

        // Update Agency 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAgency([FromForm] Agency agency)
        {
            try
            {              
                agency.Updateby = User.Identity.Name;
                agency.Createdby = User.Identity.Name;
                agency.LocationName = string.Empty;
                var result = await _masterData.UpdateAgency(agency);
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }
        }


        private static StandardResultModel VerifyGuidValue(FileSetting fileObj)
        {
            try
            {
                var listcollectors = JsonConvert.DeserializeObject<List<GuidMd>>(fileObj.Agencies);
                bool val = true;
               
                var coll = listcollectors.Where(e => !Guid.TryParse(e.Locationid, out _)).FirstOrDefault();

                if (coll != null)
                {
                    return new StandardResultModel { IsSuccess = false, Message = $"Vérifier la région de {coll.Name}" };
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
        public async Task<IActionResult> UploadFileAgency(FileSetting fileObj)
        {
            try
            {
                var result = VerifyGuidValue(fileObj);

                if (!result.IsSuccess)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = result.Message });
                }

                var listagencies = JsonConvert.DeserializeObject<List<Agency>>(fileObj.Agencies);

                if (listagencies.Count < 1)
                {
                    return Json(new StandardResultModel { IsSuccess = false, Message = "Vérifier le contenu du fichier." });
                }

                var IsSave = await SaveLocationsCSVFile(listagencies);

                if (IsSave.IsSuccess)
                {
                    return Json(new StandardResultModel { IsSuccess = true, Message = "Agences enregistrées." });
                }

                return Json(new StandardResultModel { IsSuccess = false, Message = IsSave.Message });

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" });
            }

        }
        private async Task<StandardResultModel> SaveLocationsCSVFile(List<Agency> agencies)
        {
            try
            {


                if (agencies.Any())
                {
                    var test = agencies.Distinct().ToList();
                    //***** Vérifier les Tpe**
                    foreach (var item in test)
                    {

                        if (item.Name == null)
                        { return new StandardResultModel { IsSuccess = false, Message = $"Renseigner correstement les valeurs." }; }

                    }

                    var model = new AgencyposMulti
                    {
                        Agencies = test
                    };
                    var rescreate = await _masterData.CreateAgencyMulti(model);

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

            string filePath = $"{Directory.GetCurrentDirectory()}{@"/wwwroot/TemplateFilelist/ListeAgencyTemplate.csv"}";
            string tempFile = Convert.ToBase64String(System.IO.File.ReadAllBytes(filePath));
            byte[] decodedFromBase64 = Convert.FromBase64String(tempFile);
            return File(decodedFromBase64, "text/csv", "ListeAgencyTemplate.csv");

        }
    }
}
