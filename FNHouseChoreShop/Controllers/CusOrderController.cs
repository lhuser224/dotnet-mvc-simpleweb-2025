using FNHouseChoreShop.Identity;
using FNHouseChoreShop.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Net;
using System.Data.Entity;

namespace FNHouseChoreShop.Controllers
{
    [Authorize]
    public class CusOrderController : Controller
    {
        private AppDbContext db = new AppDbContext();
        // GET: CusOrder
        public ActionResult CusOrder(int Total )
        {
            var list = Session["Cart"] as List<OrderDetail>;
            if (list.Count == 0)
            {
                return RedirectToAction("CusOrderDetail", "CusOrderDetail");
            }
            var userid = User.Identity.GetUserId();
            var user = db.Users.Find(userid);
            var order = new Order()
            {
                order_date = DateTime.Now,
                total_amount = Total,
                User=user,
                User_id= user.Id,
                PayType="COD"
            };
            //ViewBag.product_id = new SelectList(db.Products, "product_id", "name", orderDetail.product_id);
            ViewBag.PayType = new SelectList(new List<string>() { "COD","Vnpay"},order.PayType);
            ViewBag.AddressId = null;

            var Listadd = new SelectList(order.User.Addresses.Select(a => new
            {
               Id= a.Id,
                Address = a.Street + ", " + a.Ward + ", " + a.District + ", " + a.Province
            }), "Id", "Address",order.AddressId);

            if(Listadd.Any())
            {
                ViewBag.AddressId = Listadd;
            }
            else
            {
                TempData["AlertMessage"] = "Please Register a Valid Address to continue order";
                return RedirectToAction("Index","Addresses");
            }

            return View(order);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CusOrder(Order order)
        {
            var list = Session["Cart"] as List<OrderDetail>;
            //var userid = User.Identity.GetUserId();
            var user = db.Users.Find(order.User_id);
            order.User = user;
            string rs;
            //order.User = user;
            //order.User_id = user.Id;
            if (list.Count == 0)
            {
                return RedirectToAction("CusOrderDetail", "CusOrderDetail");
            }
            if (!ModelState.IsValid)
            {
                RedirectToAction("CusOrderDetail", "CusOrderDetail");
            }
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Orders.Add(order);
                    db.SaveChanges();

                    if (order.status == "Failed" && order.PayType=="COD")
                    {
                        foreach (var item in list)
                        {
                            item.order_id = order.order_id;
                            var pro = db.Products.FirstOrDefault(id => id.product_id == item.product_id);
                            if (pro != null)
                            {
                                pro.stock_quantity -= item.quantity;
                                item.Product = null;
                            }
                        }
                        order.status = "Wait";
                        db.OrderDetails.AddRange(list);
                        db.SaveChanges();
                    }
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();

                    if (order.order_id > 0)
                    {
                        order.status = "Failed";
                        db.SaveChanges();
                    }                    
                }
            }
            if (order.PayType == "COD" && order.status!="Failed")
            {
                list.Clear();
                Session["Cart"] = list;
                rs = order.status;
                return RedirectToAction("History", "CusOrder", new { rs = rs });
            }                
            if(order.PayType!="COD")
                return RedirectToAction("PaymentPage", "Vnpay", order);
            rs = order.status;
            return RedirectToAction("History", "CusOrder", new { rs = rs });

        }
        public ActionResult History(string rs)
        {
            var userid = User.Identity.GetUserId();
            var Order = db.Orders.Include(o => o.Address).Where(c => c.User_id == userid).OrderByDescending(o => o.order_id).ToList();
            ViewBag.rs = rs;
            return View(Order);
        }
        public ActionResult Cusvnp(int orderid, string rs)
        {
            var list = Session["Cart"] as List<OrderDetail>;
            //var userid = User.Identity.GetUserId();
            var order = db.Orders.Find(orderid);
            var user = db.Users.Find(order.User_id);
            order.User = user;
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    if (order.status != "Failed")
                    {
                        foreach (var item in list)
                        {
                            item.order_id = order.order_id;
                            var pro = db.Products.FirstOrDefault(id => id.product_id == item.product_id);
                            if (pro != null)
                            {
                                pro.stock_quantity -= item.quantity;
                                item.Product = null;
                            }
                        }
                        db.OrderDetails.AddRange(list);
                        db.SaveChanges();
                        transaction.Commit();
                    }
                    list.Clear();
                    Session["Cart"] = list;                    
                }
                catch
                {
                    transaction.Rollback();

                    if (order.order_id > 0)
                    {
                        order.status = "Failed";
                        db.SaveChanges();
                    }
                }
            }
            return RedirectToAction("History", "CusOrder", new { rs = rs });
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