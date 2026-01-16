using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using FNHouseChoreShop.AddressAPI;
using FNHouseChoreShop.Identity;
using Microsoft.AspNet.Identity;

namespace FNHouseChoreShop.Controllers
{
    [Authorize] // Yêu cầu đăng nhập để truy cập
    public class AddressesController : Controller
    {
        private AppDbContext db = new AppDbContext();
        private AddressService _addressService = new AddressService();
        private string CurrentUserId => User.Identity.GetUserId();

        // GET: Addresses
        public ActionResult Index()
        {
            // Chỉ lấy địa chỉ của user hiện tại
            var addresses = db.Addresses
                .Where(a => a.UserId == CurrentUserId)
                .Include(a => a.User)
                .ToList();

            return View(addresses);
        }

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

        // GET: Addresses/Create
        //public ActionResult Create()
        //{
        //    // Không cần SelectList vì sẽ tự gán UserId hiện tại
        //    return View();
        //}
        public async Task<ActionResult> Create()
        {
            var provinces = await _addressService.GetProvinces();
            ViewBag.Provinces = new SelectList(provinces, "code", "name");
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> GetDistricts(string provinceCode)
        {
            var districts = await _addressService.GetDistricts(provinceCode);
            return Json(districts.Select(d => new {
                id = d.code,  // Đảm bảo trả về code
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

        // POST: Addresses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Province,District,Ward,Street")] Address address)
        {
            if (ModelState.IsValid)
            {
                address.UserId = CurrentUserId;

                db.Addresses.Add(address);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(address);
        }

        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Chỉ cho phép sửa địa chỉ của chính mình
            Address address = db.Addresses
                .FirstOrDefault(a => a.Id == id && a.UserId == CurrentUserId);

            if (address == null)
            {
                return HttpNotFound();
            }

            // Thêm dòng này để khởi tạo ViewBag.Provinces
            var provinces = await _addressService.GetProvinces();
            ViewBag.Provinces = new SelectList(provinces, "code", "name");

            return View(address);
        }

        // POST: Addresses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Province,District,Ward,Street")] Address address)
        {
            if (ModelState.IsValid)
            {
                // Đảm bảo địa chỉ thuộc về user hiện tại
                address.UserId = CurrentUserId;

                db.Entry(address).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(address);
        }

        // GET: Addresses/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Chỉ cho phép xem địa chỉ của chính mình
            Address address = db.Addresses
                .FirstOrDefault(a => a.Id == id && a.UserId == CurrentUserId);

            if (address == null)
            {
                return HttpNotFound();
            }
            return View(address);
        }

        // POST: Addresses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // Chỉ cho phép xóa địa chỉ của chính mình
            Address address = db.Addresses
                .FirstOrDefault(a => a.Id == id && a.UserId == CurrentUserId);

            if (address != null)
            {
                db.Addresses.Remove(address);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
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