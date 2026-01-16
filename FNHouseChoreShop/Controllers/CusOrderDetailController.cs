using FNHouseChoreShop.Identity;
using FNHouseChoreShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
namespace FNHouseChoreShop.Controllers
{
    public class CusOrderDetailController : Controller
    {
        private AppDbContext db = new AppDbContext();
        // GET: CusOrderDetail        
        public ActionResult CusOrderDetail()
        {
            var list = Session["Cart"] as List<OrderDetail>;
            long total = 0;            
            var productList = db.Products.ToList();
            if (list == null || list.Count == 0)
            {
                ViewBag.alert = "alert";
                return View();
            }
            foreach (var it in list)
            {
                var RP = productList.FirstOrDefault(p => p.product_id == it.product_id);

                var Readnumstock = -1;
                if (RP != null)
                    Readnumstock = RP.stock_quantity;

                it.quantity = Readnumstock >= 1 ? (it.quantity > Readnumstock ? Readnumstock : it.quantity) : 0;
            }

            var Count = list.Count; 
            list.RemoveAll(it => it.quantity == 0);
            if (Count != list.Count)
            {
                ViewBag.cry = "Unfortunately, the product you want to buy is out of stock due to" +
                    " being placed by another customer and has been removed from your cart. We apologize for this inconvenience. ";
            }
            if (list == null || list.Count == 0)
            {
                ViewBag.alert = "alert";
                return View();
            }

            for (int i = 0; i < list.Count; i++)
            {
                list[i].price = list[i].Product.price * list[i].quantity * (100 - list[i].Product.sale) / 100;
                total += list[i].price;
            }
            Session["Cart"] = list;
            ViewBag.Total = total;
            return View(list);
        }
        [HttpPost]
        public JsonResult DeleteCart(int? id)
        {
            var list = Session["Cart"] as List<OrderDetail>;
            var del = list.FirstOrDefault(p => p.Product.product_id == id);
            list.Remove(del);
            Session["Cart"] = list;
            return Json(new { success = true });
        }
        [HttpPost]
        public JsonResult UpdateCart(int? id, int quantity)
        {
            var list = Session["Cart"] as List<OrderDetail>;
            var up = list.FirstOrDefault(p => p.Product.product_id == id);
            if (quantity < 1)
                return Json(new { success = false, message = "Số lượng phải là một số lớn hơn hoặc bằng 1." });
            up.quantity = quantity;
            Session["Cart"] = list;
            return Json(new { success = true });
        }
        public ActionResult CusOrderDetailList(int id)
        {
            var orderDetails = db.OrderDetails.Include(o => o.Product).Where(o=>o.Order.order_id==id);
            return View(orderDetails.ToList());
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