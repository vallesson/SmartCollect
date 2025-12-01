using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Sotels.SmartCollect.Web.Const;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Db;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Models.Members;
using Sotels.SmartCollect.Web.Models.Reversal;
using Sotels.SmartCollect.Web.Models.UserProfiles;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class BackReversalRequestController : Controller
    {
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly Icollector _icollector;
        private readonly Imember _imember;
        private readonly IPayment _payment;
        private readonly ICollect _collect;
        private readonly sc_collectorContext _context;
        private readonly ColorsSettings _colorsSettings;
        public BackReversalRequestController(Icollector icollector, IOptions<ColorsSettings> colorsSettings, sc_collectorContext context,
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
            ViewBag.BackReversalRequestActive = "active";
            ViewBag.ReversementOpen = "show";
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;
          
            return View();
        }


        public async Task<IActionResult> AddReversalAsync(Guid id)
        {
            var models = await _payment.GetSettingApiPayement();
            ViewBag.CountryCode = models.Count > 0 ? models[0].CountryCode : "";
            var model = await _collect.GetSingleActivity(id);
      
            return PartialView(model);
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

                var res = await _payment.GetReversalNumber(id);
                model.ReversalNumber = res; 


                return PartialView("Edit", model);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                ViewBag.Message = "Erreur survenue";
                return PartialView("Edit");
            }

        }

        [HttpGet]
        public async Task<IActionResult> CanAccessReversalForm(Guid activityId)
        {
            bool isCompleted = await _payment.IsLastReversalCompleted(activityId);
            return Json(new { canAccess = isCompleted });
        }
        public async Task<IActionResult> GetActivityPayByMember(Guid id)
        {
            try
            {
                var res = await _payment.GetActivityPayByMember(id);

                return Json(new { data = res });

            } //*** End Try *****
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Models.Member>() });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMembersByActivity(Guid activityId)
        {
            try
            {
                var res = await _payment.GetMembersWithoutReversal(activityId);
                return Json(res);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json( new List<Models.Member>());
            }
          
        }


        [HttpPost]
        public async Task<IActionResult> SubmitReversal([FromBody] ReversalRequestDto reversalRequestMd)
        {
            try
            {
                if (reversalRequestMd == null || string.IsNullOrEmpty(reversalRequestMd.Operator) || string.IsNullOrEmpty(reversalRequestMd.PhoneNumber))
                {
                    return Ok(new { issucess = false, message = "Données invalides." });
                }
              
                var reversal = new CreateReversalRequestMd
                {
                    Provider = reversalRequestMd.Operator,                    
                    ActivityId = reversalRequestMd.ActivityId,
                    Amount = reversalRequestMd.Amount,
                    Createby = User.Identity.Name,
                    CreateDate = DateTime.Now,
                    Memberid = reversalRequestMd.Memberid,  
                    Msisdn = reversalRequestMd.PhoneNumber,
                    ReversalId = Guid.NewGuid(),
                    ReversalStatus = StatusReversal.Attente

                };

                var result = await _payment.CreateReverslRequest(reversal);
                return Ok(new { issucess = result.IsSuccess, message = result.Message });

              
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Ok(new { issucess = false, message = "Erreur lors du chargement des membres." });
            }
        }

        // GET: BackReversalRequestController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: BackReversalRequestController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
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

        // GET: BackReversalRequestController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: BackReversalRequestController/Delete/5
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
