using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Db;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class PaymentsController : Controller
    {
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly Icollector _icollector;
        private readonly Imember _imember;
        private readonly IPayment _payment;
        private readonly sc_collectorContext _context;
        private readonly ColorsSettings _colorsSettings;
        public PaymentsController(Icollector icollector, IOptions<ColorsSettings> colorsSettings, sc_collectorContext context,
            UserManager<SmartCollectUserIdentity> userManager, Imember imember, IPayment payment) 
        { 
            _payment = payment;
            _icollector = icollector;
            _context = context;
            _colorsSettings = colorsSettings.Value;
            _imember = imember;
            _userManager = userManager;
        }
        // GET: PaymentsController
        public async Task<IActionResult> Index()
        {
            ViewBag.PaymentsActive = "active";
            ViewBag.Primarycolor = _colorsSettings.Primarycolor;
            ViewBag.Secondarycolor = _colorsSettings.Secondarycolor;
            ViewBag.ConsultationsOpen = "show";
            ViewBag.Collectors = new SelectList(await _icollector.GetListCollectors(), "Collectorid", "FullName");
            ViewBag.Members = new SelectList(await _imember.GetLisMembers(), "Memberid", "FullName");


            var employee = new Models.EmployeeModel();

            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            if (user != null)
            {
                var employ = await _context.Employee.FirstOrDefaultAsync(e => e.Ididentity == user.Id);
                if (employ != null)
                {
                    employee.Agencyid = employ.Agencyid;
                    employee.Locationid = employ.Locationid;
                    employee.Zonecode = employ.Zonecode;
                }
            }
           
            if (employee.Agencyid is Guid && employee.Agencyid != Guid.Empty)
            {
                var colls = await _icollector.FilterCollectors(new SearchModel { Agencyid = employee.Agencyid  });
                ViewBag.Agencies = new SelectList(colls, "Agencyid", "Name");
            }
            if (!string.IsNullOrWhiteSpace(employee.Zonecode))
            {
                var membs = await _imember.FilterMembers(new SearchModel { ZoneCode = employee.Zonecode });
                ViewBag.Members = new SelectList(membs, "Memberid", "FullName");
            }

            return View();
        }

        public async Task<ActionResult> SearchTransaction(Guid memberid, Guid collectorid, string datedebut, string datefin)
        {
            try
            {

                var collector = await _icollector.GetCollectorByLogin(User.Identity.Name);
                if(collector.Collectorid != Guid.Empty) {
                    collectorid = collector.Collectorid;
                }

                var spdbut = datedebut.Split('/');
                var spdfin = datefin.Split('/');

                var t1 = $" {spdbut[1]}/{spdbut[0]}/{spdbut[2]}";
                var t2 = $" {spdfin[1]}/{spdfin[0]}/{spdfin[2]}";

                DateTime Datedebut = Convert.ToDateTime(t1);
                DateTime Datefin = Convert.ToDateTime(t2);

                SearchModel queryArg = new() { StartDate = Datedebut, EndDate = Datefin, Collectorid = collectorid, Memberid= memberid };

                var result = await _payment.SearchTransaction(queryArg);                
                
                return Json(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Json(new { data = new List<TransactionModel>() });
            }
        }

     
    }
}
