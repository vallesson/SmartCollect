using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class HomeCollectorsController : Controller
    {
        // GET: HomeCollectorsController
        public ActionResult Index()
        {
            return View();
        }

        // GET: HomeCollectorsController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: HomeCollectorsController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: HomeCollectorsController/Create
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

        // GET: HomeCollectorsController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: HomeCollectorsController/Edit/5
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

        // GET: HomeCollectorsController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: HomeCollectorsController/Delete/5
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
