using FNHouseChoreShop.Identity;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FNHouseChoreShop.Controllers
{
    public class HomeController : Controller
    {
        private AppDbContext db = new AppDbContext();
        public ActionResult Index()
        {
            Session["Search"] = "";
            return RedirectToAction("CusProduct", "CusProduct");
        }

        public ActionResult About()
        {
            Session["Search"] = "";
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            Session["Search"] = "";
            ViewBag.Message = "Your contact page.";

            return View();
        }

        [Authorize]
        public ActionResult MyAccount()
        {
            // Lấy ID của user hiện tại
            var userId = User.Identity.GetUserId();

            // Tìm user trong database
            var user = db.Users.Find(userId);

            if (user == null)
            {
                return HttpNotFound();
            }

            return View(user);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult MyAccount(AppUser model)
        {
            if (ModelState.IsValid)
            {
                // Lấy user từ database
                var userId = User.Identity.GetUserId();
                var user = db.Users.Find(userId);

                if (user == null)
                {
                    return HttpNotFound();
                }

                // Cập nhật thông tin
                user.Email = model.Email;
                user.PhoneNumber = model.PhoneNumber;
                user.UserName = model.UserName;

                // Lưu thay đổi
                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();

                return View(model);
            }

            return View(model);
        }
    }
}