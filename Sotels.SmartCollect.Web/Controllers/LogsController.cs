using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Sotels.SmartCollect.Web.Db;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Models.Tms;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class LogsController : Controller
    {
        private readonly sc_collectorContext _context;
        private readonly IMasterData _masterData;
        private readonly ITmsServices _tmsServices;
        private readonly ILogger<LogsController> _logger;
        private readonly ColorsSettings _colorsSettings;
        public LogsController(sc_collectorContext context, IOptions<ColorsSettings> colorsSettings, 
            ILogger<LogsController> logger, IMasterData masterData, ITmsServices tmsServices)
        {
            _logger = logger;
            _context = context;
            _colorsSettings = colorsSettings.Value;
            _masterData = masterData;
            _tmsServices = tmsServices;
        }
        // GET: LogsController
        public async Task<ActionResult> IndexAsync()
        {
             ViewBag.userMail = "";
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;
            ViewBag.ExistMail = false; ViewBag.PassExpired = false;
            ViewBag.messagpasexpired = "";
            ViewBag.PassExpiredColor = "alert-warning"; ViewBag.ConsultationsOpen = "show"; ViewBag.LogsActive = "active";
            
            return View();
        }

        public async Task<IActionResult> GetAllLogs(string daterech)
        {

            try
            {
                var res = new List<Logs>();

                var t = daterech.Split("-");

                var spdbut = t[0].Split('/');
                var spdfin = t[1].Split('/');

                var t1 = $" {spdbut[1]}/{spdbut[0]}/{spdbut[2]}";
                var t2 = $" {spdfin[1]}/{spdfin[0]}/{spdfin[2]}";


                DateTime Datedebut = Convert.ToDateTime(t1);
                DateTime DateFin = Convert.ToDateTime(t2);


                var searchdate = new SearchModel { StartDate = Datedebut, EndDate = DateFin };
                res = await _masterData.getlogsByDate(searchdate);
               
                return Json(res);

            } //*** End Try *****
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<Models.Logs>() });
            }
        }

        // GET: LogsController/Create
        public async Task<JsonResult> GetAllLogsTms(string daterech)
        {
            List<PoshistoryMd> ListwinningNumbers = new();
            try
            {
                var res = new List<PoshistoryMd>();
                var t = daterech.Split("-");

                var spdbut = t[0].Split('/');
                var spdfin = t[1].Split('/');

                var t1 = $" {spdbut[1]}/{spdbut[0]}/{spdbut[2]}";
                var t2 = $" {spdfin[1]}/{spdfin[0]}/{spdfin[2]}";


                DateTime Datedebut = Convert.ToDateTime(t1);
                DateTime DateFin = Convert.ToDateTime(t2);


                ModelSearchStats modelSearchStats = new ModelSearchStats
                {
                    datedebut = Datedebut,
                    datefin = DateFin
                };
                var result = await _tmsServices.SearchPoshistories(modelSearchStats);

                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(ListwinningNumbers);
            }
        }

        // POST: LogsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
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

        // GET: LogsController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: LogsController/Edit/5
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

        // GET: LogsController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: LogsController/Delete/5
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
