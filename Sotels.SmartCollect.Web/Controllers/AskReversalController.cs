using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Sotels.SmartCollect.Web.Const;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Db;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Models.Members;
using Sotels.SmartCollect.Web.Models.Reversal;
using Sotels.SmartCollect.Web.Models.UserProfiles;
using System.Globalization;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class AskReversalController : Controller
    {
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly Icollector _icollector;
        private readonly Imember _imember;
        private readonly IPayment _payment;
        private readonly ICollect _collect;
        private readonly sc_collectorContext _context;
        private readonly ColorsSettings _colorsSettings;
      
        public AskReversalController(Icollector icollector, IOptions<ColorsSettings> colorsSettings, sc_collectorContext context,
            UserManager<SmartCollectUserIdentity> userManager, ICollect collect, Imember imember, IPayment payment)
        {
            _payment = payment;
            _icollector = icollector;
            _context = context;
            _colorsSettings = colorsSettings.Value;
            _imember = imember;
            _userManager = userManager;
            _collect = collect;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.AskReversalActive = "active";
            ViewBag.ReversementOpen = "show";
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;            
            ViewBag.Activities = new SelectList(await _collect.Getctivities(), "ActivityId", "Name");
            return View();
        }

        public async Task<ActionResult> GetListReversal()
        {
            try
            {
                var models = await _payment.GetListReversal();
                return Json(new { data = models });
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<ReversalRequestMd>() });
            }
        }
        public async Task<ActionResult> SearchReversal( string datedebut, string datefin, Guid activityid)
        {
            try
            {
                var spdbut = datedebut.Split('/');
                var spdfin = datefin.Split('/');
                var t1 = $" {spdbut[1]}/{spdbut[0]}/{spdbut[2]}";
                var t2 = $" {spdfin[1]}/{spdfin[0]}/{spdfin[2]}";

                DateTime Datedebut = Convert.ToDateTime(t1);
                DateTime Datefin = Convert.ToDateTime(t2);

                SearchModel queryArg = new() { StartDate = Datedebut, EndDate = Datefin, ActivityId= activityid };

                var result = await _payment.SearchReversal(queryArg);

                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<ReversalRequestMd>() });
            }
        }

        public async Task<IActionResult> EditReversalModal(Guid reversalId)
        {
            var models = await _payment.GetSettingApiPayement();
            ViewBag.CountryCode = models.Count > 0 ? models[0].CountryCode : "";


            var reversal = await _payment.GetSingleReversal(reversalId);
            if (reversal != null)
            {
                ViewBag.Members = new SelectList(await _payment.GetMembersWithoutReversal(reversal.ActivityId), "Memberid", "Name");
                if (reversal.ReversalStatus == StatusReversal.Paye)
                {
                    ViewBag.ErrorMsg = $"Demande déjà traitée.\n" +
                        $"Veuillez faire une nouvelle recherche.";
                    return PartialView("EditReversalModal", reversal);
                }
            }
            return PartialView("EditReversalModal", reversal);
        }

        [HttpPost]
        public async Task<AccountCreationResult> UpdateReversal([FromBody] ReversalEditMd reversalRequestMd)
        {
            try
            {
                if (reversalRequestMd == null || string.IsNullOrEmpty(reversalRequestMd.Provider) || string.IsNullOrEmpty(reversalRequestMd.Msisdn))
                {
                    return new AccountCreationResult { IsSuccess = false, ErrorMessage = "Données invalides." };
                }

                var result = await _payment.UpdateReverslRequest(reversalRequestMd);
                return new AccountCreationResult { IsSuccess = result.IsSuccess, ErrorMessage = result.Message };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new AccountCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue." };
            }
        }

        [HttpPost]
        public async Task<AccountCreationResult> PayerAdherent([FromBody] ReversalEditMd reversalRequestMd)
        {
            try
            {
                if (reversalRequestMd == null )
                {
                    return new AccountCreationResult { IsSuccess = false, ErrorMessage = "Données invalides." };
                }
                reversalRequestMd.Updateby = User.Identity.Name;
                var result = await _payment.PayerAdherent(reversalRequestMd);
                return new AccountCreationResult { IsSuccess = result.IsSuccess, ErrorMessage = result.Message };

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new AccountCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue." };
            }
        }

        public async Task<IActionResult> ConfirmReversalModal(Guid reversalId)
        {
          
            var reversal = await _payment.GetSingleReversal(reversalId);
            if (reversal != null)
            {
                if (reversal.ReversalStatus != StatusReversal.Attente)
                {
                    ViewBag.ErrorMsg = $"Demande déjà traitée.\n" +
                        $"Veuillez faire une nouvelle recherche.";
                    return PartialView("ConfirmReversalModal", reversal);
                }
            }
            return PartialView("ConfirmReversalModal", reversal);
        }

        public async Task<IActionResult> RejetReversalModal(Guid reversalId)
        {
            var reversal = await _payment.GetSingleReversal(reversalId);
            if (reversal != null)
            {
                if (reversal.ReversalStatus != StatusReversal.Attente)
                {
                    ViewBag.ErrorMsg = $"Demande déjà traitée.\n" +
                        $"Veuillez faire une nouvelle recherche.";
                    return PartialView("RejetReversalModal", reversal);
                }
              
            }
            return PartialView("RejetReversalModal", reversal);

        }

        public async Task<AccountCreationResult> RejectReversal(RejetReversalMd reversalMd)
        {

            try
            {
                if (string.IsNullOrWhiteSpace(reversalMd.Description)) { return new AccountCreationResult { IsSuccess = false, ErrorMessage = "Renseigner le motif du rejet." }; }
                reversalMd.Updateby = User.Identity.Name;
                var result = await _payment.RejectReversal(reversalMd);
                return new AccountCreationResult { IsSuccess = result.IsSuccess, ErrorMessage = result.Message };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new AccountCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue." };
            }
        }

        public async Task<AccountCreationResult> ApproveReversal(UploadApprobReversalDocFiles fileObj)
        {
            try
            {
               
                var reversalMd = JsonConvert.DeserializeObject<RejetReversalMd>(fileObj.ReversalMd);

                #region Pièce jointe
                //if (fileObj.File != null && fileObj.File.Length > 0)
                //{
                //    using var ms = new MemoryStream();
                //    fileObj.File.CopyTo(ms);
                //    var fileBytes = ms.ToArray();
                //    reversalMd.Documentcontent = fileBytes;
                //    reversalMd.Documentname = fileObj.File.FileName;

                //}
                #endregion
                reversalMd.Updateby = User.Identity.Name;
                reversalMd.Description = string.Empty;
                reversalMd.Otp = string.Empty;
                var result = await _payment.ConfirmeReversal(reversalMd);
               
                return new AccountCreationResult { IsSuccess = result.IsSuccess, ErrorMessage = result.Message };               
             

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new AccountCreationResult { IsSuccess = false, ErrorMessage = "Erreur survenue lors de la confirmation." };
            }

        }

        // POST: AskReversalController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
