using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using FNHouseChoreShop.Models;

namespace FNHouseChoreShop.Controllers
{
    public class Order_DetailsController : Controller
    {
        private Model1 db = new Model1();

        // GET: Order_Details
        public ActionResult Index()
        {
            var order_Details = db.Order_Details.Include(o => o.Order).Include(o => o.Product);
            return View(order_Details.ToList());
        }

        // GET: Order_Details/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Order_Details order_Details = db.Order_Details.Find(id);
            if (order_Details == null)
            {
                return HttpNotFound();
            }
            return View(order_Details);
        }

        // GET: Order_Details/Create
        public ActionResult Create()
        {
            ViewBag.order_id = new SelectList(db.Orders, "order_id", "status");
            ViewBag.product_id = new SelectList(db.Products, "product_id", "name");
            return View();
        }

        // POST: Order_Details/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "order_detail_id,order_id,product_id,quantity,price")] Order_Details order_Details)
        {
            if (ModelState.IsValid)
            {
                db.Order_Details.Add(order_Details);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.order_id = new SelectList(db.Orders, "order_id", "status", order_Details.order_id);
            ViewBag.product_id = new SelectList(db.Products, "product_id", "name", order_Details.product_id);
            return View(order_Details);
        }

        // GET: Order_Details/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Order_Details order_Details = db.Order_Details.Find(id);
            if (order_Details == null)
            {
                return HttpNotFound();
            }
            ViewBag.order_id = new SelectList(db.Orders, "order_id", "status", order_Details.order_id);
            ViewBag.product_id = new SelectList(db.Products, "product_id", "name", order_Details.product_id);
            return View(order_Details);
        }

        // POST: Order_Details/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "order_detail_id,order_id,product_id,quantity,price")] Order_Details order_Details)
        {
            if (ModelState.IsValid)
            {
                db.Entry(order_Details).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.order_id = new SelectList(db.Orders, "order_id", "order_id", order_Details.order_id);
            ViewBag.product_id = new SelectList(db.Products, "product_id", "name", order_Details.product_id);
            return View(order_Details);
        }

        // GET: Order_Details/Delete/5 
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Order_Details order_Details = db.Order_Details.Find(id);
            if (order_Details == null)
            {
                return HttpNotFound();
            }
            return View(order_Details);
        }

        // POST: Order_Details/Delete/5 
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Order_Details order_Details = db.Order_Details.Find(id);
            db.Order_Details.Remove(order_Details);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult CusOrderDetail()
        {
            var list = Session["Cart"] as List<Order_Details>;
            int total=0;
            if (list == null || list.Count==0)
            {
                ViewBag.alert = "alert";
                return View(); 
            }                          

            for (int i=0; i< list.Count; i++ ) 
            {
                list[i].price = list[i].Product.price * list[i].quantity*(100-list[i].Product.sale)/100;
                total+= list[i].price;
            }
            ViewBag.Total=total;
            return View(list);
        }
        [HttpPost]
        public JsonResult DeleteCart(int? id)
        {
            var list = Session["Cart"] as List<Order_Details>;
            var del = list.FirstOrDefault(p => p.Product.product_id == id);
            list.Remove(del);
            Session["Cart"] = list;
            return Json(new { success = true });
        }
        [HttpPost]
        public JsonResult UpdateCart(int? id, int quantity)
        {
            var list = Session["Cart"] as List<Order_Details>;
            var up = list.FirstOrDefault(p => p.Product.product_id == id);
            if(quantity < 1)
                return Json(new { success = false, message = "Số lượng phải là một số lớn hơn hoặc bằng 1." });
            up.quantity = quantity;
            Session["Cart"] = list;
            return Json(new { success = true });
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
