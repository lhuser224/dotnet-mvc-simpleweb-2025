using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using FNHouseChoreShop.Identity;
using FNHouseChoreShop.Filters;

namespace FNHouseChoreShop.Areas.Admin.Controllers
{
    [AdminAuthorization]
    public class AppUsersController : Controller
    {
        private AppDbContext db = new AppDbContext();

        // GET: Admin/AppUsers
        public ActionResult Index()
        {
            return View(db.Users.Include(dng => dng.Addresses).ToList());
        }

        // GET: Admin/AppUsers/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AppUser appUser = db.Users.Find(id);
            if (appUser == null)
            {
                return HttpNotFound();
            }
            return View(appUser);
        }

        // GET: Admin/AppUsers/Create
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Email,EmailConfirmed,PasswordHash,SecurityStamp,PhoneNumber,PhoneNumberConfirmed,TwoFactorEnabled,LockoutEndDateUtc,LockoutEnabled,AccessFailedCount,UserName")] AppUser appUser)
        {
            if (db.Users.Any(u => u.UserName == appUser.UserName))
            {
                ModelState.AddModelError("UserName", "Username already exists");
            }

            // Kiểm tra trùng email
            if (db.Users.Any(u => u.Email == appUser.Email))
            {
                ModelState.AddModelError("Email", "Email already registered");
            }

            // Kiểm tra trùng số điện thoại
            if (db.Users.Any(u => u.PhoneNumber == appUser.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "Phone number already registered");
            }

            if (ModelState.IsValid)
            {
                db.Users.Add(appUser);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(appUser);
        }

        // GET: Admin/AppUsers/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AppUser appUser = db.Users.Find(id);
            if (appUser == null)
            {
                return HttpNotFound();
            }
            return View(appUser);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Email,EmailConfirmed,PasswordHash,SecurityStamp,PhoneNumber,PhoneNumberConfirmed,TwoFactorEnabled,LockoutEndDateUtc,LockoutEnabled,AccessFailedCount,UserName")] AppUser appUser)
        {
            var existingUser = db.Users.Find(appUser.Id);

            if (existingUser == null)
            {
                return HttpNotFound();
            }

            // Kiểm tra trùng username (trừ user hiện tại)
            if (db.Users.Any(u => u.UserName == appUser.UserName && u.Id != appUser.Id))
            {
                ModelState.AddModelError("UserName", "Username already exists");
            }

            // Kiểm tra trùng email (trừ user hiện tại)
            if (db.Users.Any(u => u.Email == appUser.Email && u.Id != appUser.Id))
            {
                ModelState.AddModelError("Email", "Email already registered");
            }

            // Kiểm tra trùng số điện thoại (trừ user hiện tại)
            if (db.Users.Any(u => u.PhoneNumber == appUser.PhoneNumber && u.Id != appUser.Id))
            {
                ModelState.AddModelError("PhoneNumber", "Phone number already registered");
            }

            if (ModelState.IsValid)
            {
                db.Entry(appUser).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(appUser);
        }

        // GET: Admin/AppUsers/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AppUser appUser = db.Users.Find(id);
            if (appUser == null)
            {
                return HttpNotFound();
            }
            return View(appUser);
        }

        // POST: Admin/AppUsers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            AppUser appUser = db.Users.Find(id);
            db.Users.Remove(appUser);
            db.SaveChanges();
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
