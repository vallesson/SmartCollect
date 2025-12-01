using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sotels.SmartCollect.Web.Controllers.ChartControllers;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly Icollector _icollector;
        private readonly ILogger<HomeController> _logger;
        private readonly DashboarService _dashboarService;
        private readonly ColorsSettings _colorsSettings;
        public HomeController(ILogger<HomeController> logger, IOptions<ColorsSettings> colorsSettings, DashboarService dashboarService, Icollector icollector)
        {
            _logger = logger;
            _dashboarService = dashboarService;
            _icollector = icollector;
            _colorsSettings = colorsSettings.Value;
        }

        public async Task<IActionResult> IndexAsync()
        {
           
                ViewBag.TableaudebordActive = "active";
                NumberFormatInfo nfi = new CultureInfo("en-US", false).NumberFormat; nfi.NumberGroupSeparator = " ";
                ViewBag.TotalAmountsuccess = 0;
                ViewBag.TotalAmountcommission = 0;
                ViewBag.TotalAmount = 0;
                ViewBag.Primarycolor = _colorsSettings.Primarycolor;
                ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;
                ViewBag.TotalReversalAmount = 0;
                ViewBag.GlobalAmountcommission = 0;

                var total = await _dashboarService.GetTotalAmountSuccess();
                ViewBag.TotalAmount = Convert.ToInt64(total).ToString("N0", nfi);

                var collector = await _icollector.GetCollectorByLogin(User.Identity.Name);
                if (collector != null && collector.Collectorid is Guid && collector.Collectorid != Guid.Empty)
                {
                    var totalAmountTransactsuccess = await _dashboarService.GetTotalAmountSuccessByCollector(collector.Collectorid);
                    var totalAmountTransactcommission = await _dashboarService.GetTotalAmountCommissionByCollector(collector.Collectorid);
                    ViewBag.TotalAmountsuccess = Convert.ToInt64(totalAmountTransactsuccess).ToString("N0", nfi);
                    ViewBag.TotalAmountcommission = Convert.ToInt64(totalAmountTransactcommission).ToString("N0", nfi);
                }
                else
                {
                    var globalTransactcommission = await _dashboarService.GetTotalAmountCommission();
                    var globalreversal = await _dashboarService.GetTotalAmountReversal();
                    ViewBag.GlobalAmountcommission = Convert.ToInt64(globalTransactcommission).ToString("N0", nfi);
                    ViewBag.TotalReversalAmount = Convert.ToInt64(globalreversal).ToString("N0", nfi);
                }

                return View();
            
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
