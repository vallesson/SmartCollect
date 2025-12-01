using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Sotels.SmartCollect.Web.Interfaces;
using System.Globalization;

namespace Sotels.SmartCollect.Web.Controllers.ChartControllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly DashboarService _dashboarService;
        private readonly Icollector _icollector;
        public DashboardController(DashboarService dashboarService, Icollector icollector)
        {
            _dashboarService = dashboarService;
            _icollector = icollector;
        }


      // GET: DashboardController
        public async Task<ActionResult> Index()
        {
           
            return View();
        }


        #region DashBoard Admin or Manager
        public async Task<ContentResult> TransactByCollector()
        {
            var data = await _dashboarService.TransactByCollector();

            JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };
            return Content(JsonConvert.SerializeObject(data, _jsonSetting), "application/json");
        }

        public async Task<ContentResult> TransactByProvider()
        {
            var data = await _dashboarService.TransactByProvider();

            JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };
            return Content(JsonConvert.SerializeObject(data, _jsonSetting), "application/json");
        }

        public async Task<ContentResult> GlobalTransactByZones()
        {
            JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };
            try
            {
                var data = await _dashboarService.GlobalTransByZone();

                return Content(JsonConvert.SerializeObject(data, _jsonSetting), "application/json");
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Content(JsonConvert.SerializeObject("", _jsonSetting), "application/json");
            }

        }


        #endregion

        #region DashBoard Client

        public async Task<ContentResult> CollectorTransByProvider()
        {
            JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };
            try
            {
                var collector = await _icollector.GetCollectorByLogin(User.Identity.Name);

                if(collector == null) { return Content(JsonConvert.SerializeObject("", _jsonSetting), "application/json"); }


                var data = await _dashboarService.CollectorTransByProvider(collector.Collectorid);

                return Content(JsonConvert.SerializeObject(data, _jsonSetting), "application/json");
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Content(JsonConvert.SerializeObject("", _jsonSetting), "application/json");
            }
           
        }
        
        public async Task<ContentResult> TransactByZones()
        {
            JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };
            try
            {
                var collector = await _icollector.GetCollectorByLogin(User.Identity.Name);

                if(collector == null) { return Content(JsonConvert.SerializeObject("", _jsonSetting), "application/json"); }


                var data = await _dashboarService.CollectorTransByZone(collector.Collectorid);

                return Content(JsonConvert.SerializeObject(data, _jsonSetting), "application/json");
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Content(JsonConvert.SerializeObject("", _jsonSetting), "application/json");
            }
           
        }
        
        
        #endregion





        // GET: DashboardController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DashboardController/Create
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

        // GET: DashboardController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: DashboardController/Edit/5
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

        // GET: DashboardController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: DashboardController/Delete/5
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
