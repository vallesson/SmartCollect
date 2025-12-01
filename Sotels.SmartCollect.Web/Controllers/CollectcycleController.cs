using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class CollectcycleController : Controller
    {
        private readonly Imember _imember;
        private readonly IPayment _payment;
        private readonly ColorsSettings _colorsSettings;
        public CollectcycleController(Imember imember, IPayment payment, IOptions<ColorsSettings> colorsSettings)
        {
            _imember = imember;
            _colorsSettings = colorsSettings.Value;
            _payment = payment;
        }

        // GET: CollectcycleController
        public async Task<IActionResult> Index()
        {
            ViewBag.CollectcycleActive = "active";
            ViewBag.ConsultationsOpen = "show";
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;

            ViewBag.Members = new SelectList(await _imember.GetLisMembers(), "Memberid", "FullName");
            return View();
        }


        public async Task<ActionResult> SearchCollectCycles(Guid memberid, string datedebut, string datefin)
        {
            try
            {
                var spdbut = datedebut.Split('/');
                var spdfin = datefin.Split('/');

                var t1 = $" {spdbut[1]}/{spdbut[0]}/{spdbut[2]}";
                var t2 = $" {spdfin[1]}/{spdfin[0]}/{spdfin[2]}";

                DateTime Datedebut = Convert.ToDateTime(t1);
                DateTime Datefin = Convert.ToDateTime(t2);

                SearchModel queryArg = new() { StartDate = Datedebut, EndDate = Datefin, Memberid = memberid };

                var result = await _imember.ListCollectcycles(queryArg);

                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<TransactionModel>() });
            }
        }

        public async Task<IActionResult> Details(Guid id)
        {

           //var result = await _payment.GetTransactionByCollectcycle(id);
            ViewBag.id = id;
            return PartialView();
        }
        public async Task<IActionResult> GetTransactionByCollectcycle(Guid id)
        {
            try
            {
                var res = await _payment.GetTransactionByCollectcycle(id);

                return Json(new { data = res.ToList() });

            } //*** End Try *****
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Models.TransactionSearchMd>() });
            }
        }

        // GET: CollectcycleController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: CollectcycleController/Edit/5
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

        // GET: CollectcycleController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CollectcycleController/Delete/5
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
