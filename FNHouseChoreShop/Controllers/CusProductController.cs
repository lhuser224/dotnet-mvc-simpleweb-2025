using FNHouseChoreShop.Identity;
using FNHouseChoreShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.Entity;
using Microsoft.AspNet.Identity;

namespace FNHouseChoreShop.Controllers
{
    public class CusProductController : Controller
    {
        private AppDbContext db = new AppDbContext();
        // GET: CusProduct
        public ActionResult Search(string query)
        {
            Session["Search"] = query;
            return RedirectToAction("CusProduct");
        }
        public ActionResult CusProduct(string sortprice, decimal? minprice, decimal? maxprice, string sort, int page = 1)
        {
            ViewBag.nofound = false;
            ViewBag.Search = Session["Search"];
            ViewBag.Categories=db.Categories.Where(c => c.category_name!=null).ToList();
            string query = ViewBag.Search;
            var products = db.Products.Include(p => p.Category).Where(p => p.image_url != null && p.stock_quantity>0).ToList();
            if (minprice.HasValue)
            {
                products = products.Where(p => p.price >= minprice.Value).ToList();
            }
            if (maxprice.HasValue)
            {
                products = products.Where(p => p.price <= maxprice.Value).ToList();
            }
            ViewBag.ErrorMess = "";
            if (products.Count == 0)
            {
                ViewBag.ErrorMess = "Not Found Any Products";
            }
            if (minprice > maxprice)
            {
                ViewBag.ErrorMess = "Min price can't be lager than max price";
            }
            if (!string.IsNullOrEmpty(query))
            {
                products = db.Products
                             .Where(p => p.Category.category_name.Contains(query) || p.name.Contains(query))
                             .ToList();
                if (products.Count == 0)
                {
                    ViewBag.nofound = true;
                    products = db.Products.Include(p => p.Category).Where(p => p.image_url != null).ToList();
                }
            }
            if (!string.IsNullOrEmpty(sort))
            {
                if (sort == "newest")
                {
                    products = products.OrderByDescending(p => p.product_id).ToList();
                }
                else if (sort == "popular")
                {
                    var productSales = products
                        .GroupJoin(db.OrderDetails,
                        product => product.product_id,
                        orderDetail => orderDetail.product_id,
                        (product, orderDetails) => new
                        {
                            Product = product,
                            TotalSales = orderDetails.Any() ? orderDetails.Sum(od => od.quantity) : 0
                        })
                        .OrderByDescending(x => x.TotalSales)
                        .ToList();
                    List<Product> ls = new List<Product>();
                    foreach (var product in productSales) {
                        ls.Add(product.Product);
                    }
                    products = ls;
                }
            }
            if (!string.IsNullOrEmpty(sortprice))
            {
                if (sortprice == "lowToHigh")
                {
                    products = products.OrderBy(p => p.price).ToList();
                }
                else if (sortprice == "highToLow")
                {
                    products = products.OrderByDescending(p => p.price).ToList();
                }
            }
            int ProPerPage = 12;
            int pages = Convert.ToInt16(Math.Ceiling((double)products.Count / (double)ProPerPage));
            ViewBag.NP = pages;
            ViewBag.Page = page;
            int skip = (page - 1) * ProPerPage;
            products = products.Skip(skip).Take(ProPerPage).ToList();
            return View(products);
        }
        public ActionResult MiniCusProduct(int? id)
        {
            var pi = db.Products.Find(id);
            var products = db.Products.Include(p => p.Category).Where(p => p.image_url != null && p.product_id != id && p.category_id==pi.category_id ).Take(4);
            return PartialView(products.ToList());
        }
        public ActionResult CusProductDetail(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }
        [HttpPost]
        public ActionResult AddToCart(int productId, int quantity)
        {
            var cart = Session["Cart"] as List<OrderDetail>;
            int Readnumstock = -1;
            if (cart == null)
            {
                cart = new List<OrderDetail>();
            }
            var existingItem = cart.FirstOrDefault(c => c.Product.product_id == productId);
            var readP = db.Products.FirstOrDefault(c => c.product_id == productId);

            if (existingItem != null)
            {
                if (quantity != 1)
                    existingItem.quantity = quantity;
                existingItem.quantity += quantity;
                quantity = existingItem.quantity;
                if (readP != null)
                    Readnumstock = readP.stock_quantity;
                existingItem.quantity = Readnumstock >= 1 ? (quantity > Readnumstock ? Readnumstock : quantity) : 0;
            }
            else
            {
                var pro = db.Products.Include(p => p.Category).FirstOrDefault(pr => pr.product_id == productId);
                cart.Add(new OrderDetail { Product = pro, quantity = quantity, product_id = pro.product_id });
            }

            Session["Cart"] = cart;
            return PartialView("Cart");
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