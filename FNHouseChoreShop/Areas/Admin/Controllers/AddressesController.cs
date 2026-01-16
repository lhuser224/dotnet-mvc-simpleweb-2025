using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using FNHouseChoreShop.AddressAPI;
using FNHouseChoreShop.Identity;
using FNHouseChoreShop.Filters;

namespace FNHouseChoreShop.Areas.Admin.Controllers
{
    [AdminAuthorization]
    public class AddressesController : Controller
    {
        private AppDbContext db = new AppDbContext();
        private AddressService _addressService = new AddressService();

        // GET: Admin/Addresses
        public ActionResult Index()
        {
            var addresses = db.Addresses.Include(a => a.User);
            return View(addresses.ToList());
        }

        // GET: Admin/Addresses/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Address address = db.Addresses.Find(id);
            if (address == null)
            {
                return HttpNotFound();
            }
            return View(address);
        }

        // GET: Admin/Addresses/Create
        public async Task<ActionResult> Create()
        {
            var provinces = await _addressService.GetProvinces();
            ViewBag.Provinces = new SelectList(provinces, "code", "name");
            ViewBag.UserId = new SelectList(db.Users, "Id", "Email");
            return View();
        }

        // POST: Admin/Addresses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Province,District,Ward,Street,UserId")] Address address)
        {
            if (ModelState.IsValid)
            {
                db.Addresses.Add(address);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.UserId = new SelectList(db.Users, "Id", "Email", address.UserId);
            return View(address);
        }

        // GET: Admin/Addresses/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Address address = db.Addresses.Find(id);
            if (address == null)
            {
                return HttpNotFound();
            }

            var provinces = await _addressService.GetProvinces();
            ViewBag.Provinces = new SelectList(provinces, "code", "name");
            ViewBag.UserId = new SelectList(db.Users, "Id", "Email", address.UserId);

            return View(address);
        }

        // POST: Admin/Addresses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Province,District,Ward,Street,UserId")] Address address)
        {
            if (ModelState.IsValid)
            {
                db.Entry(address).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.UserId = new SelectList(db.Users, "Id", "Email", address.UserId);
            return View(address);
        }

        // GET: Admin/Addresses/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Address address = db.Addresses.Find(id);
            if (address == null)
            {
                return HttpNotFound();
            }

            return View(address);
        }

        // POST: Admin/Addresses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Address address = db.Addresses.Find(id);
            db.Addresses.Remove(address);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // API endpoints for address selection
        [HttpPost]
        public async Task<JsonResult> GetDistricts(string provinceCode)
        {
            var districts = await _addressService.GetDistricts(provinceCode);
            return Json(districts.Select(d => new {
                id = d.code,
                text = d.name
            }));
        }

        [HttpPost]
        public async Task<JsonResult> GetWards(string districtCode)
        {
            try
            {
                var wards = await _addressService.GetWards(districtCode);
                return Json(new
                {
                    success = true,
                    data = wards.Select(w => new {
                        id = w.name,
                        text = w.name
                    })
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}