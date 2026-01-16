using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using System.Web.Services.Description;
using FNHouseChoreShop.Models;
using Microsoft.Ajax.Utilities;

namespace FNHouseChoreShop.Controllers
{
    public class ProductsController : Controller
    {
        private Model1 db = new Model1();

        // GET: Products
        public ActionResult Index()
        {
            var products = db.Products.Include(p => p.Category);
            return View(products.ToList());
        }

        // GET: Products/Details/5
        public ActionResult Details(int? id)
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

        // GET: Products/Create
        public ActionResult Create()
        {
            ViewBag.category_id = new SelectList(db.Categories, "category_id", "category_name");
            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "product_id,name,description,price,category_id,image_url,stock_quantity,sale")] 
        Product product, HttpPostedFileBase image_url)
        {
            if (ModelState.IsValid)
            {
                if (image_url != null && image_url.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(image_url.FileName);
                    var path = Path.Combine(Server.MapPath("~/Uploads"), fileName);
                    image_url.SaveAs(path);
                    product.image_url = "/Uploads/" + fileName;
                }
                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.category_id = new SelectList(db.Categories, "category_id", "category_name", product.category_id);
            return View(product);
        }

        // GET: Products/Edit/5
        public ActionResult Edit(int? id)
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
            ViewBag.category_id = new SelectList(db.Categories, "category_id", "category_name", product.category_id);
            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "product_id,name,description,price,category_id,image_url,stock_quantity,sale")] Product product)
        {
            if (ModelState.IsValid)
            {
                db.Entry(product).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.category_id = new SelectList(db.Categories, "category_id", "category_name", product.category_id);
            return View(product);
        }

        // GET: Products/Delete/5
        public ActionResult Delete(int? id)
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

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Product product = db.Products.Find(id);
            db.Products.Remove(product);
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
        public ActionResult Search(string query)
        {
            Session["Search"] = query;
            ViewBag.Search = query;
            return RedirectToAction("CusProduct");
        }
        public ActionResult CusProduct(string sortprice, decimal? minprice, decimal? maxprice, string sort, int page=1)
        {
            ViewBag.nofound = false;
            ViewBag.Search = Session["Search"];
            string query = ViewBag.Search;
            var products = db.Products.Include(p => p.Category).Where(p=> p.image_url!=null).ToList();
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
                ViewBag.ErrorMess = "Not Found Any Products beetween " + minprice.ToString() + "and" + maxprice.ToString();
            }
            if (minprice > maxprice)
            {
                ViewBag.ErrorMess = "Min price can't be lager than max price";
            }            
            if (!string.IsNullOrEmpty(query))
            {
                products = db.Products
                             .Where(p => p.Category.category_name.Contains(query) || p.description.ToString().Contains(query) || p.name.Contains(query))
                             .ToList();
                if (products.Count == 0)
                {
                    ViewBag.nofound=true;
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
                    var productSales = db.Products
                        .GroupJoin( db.Order_Details,
                        product => product.product_id, 
                        orderDetail => orderDetail.product_id, 
                        (product, orderDetails) => new 
                        {
                            Product = product,
                            TotalSales = orderDetails.Any() ? orderDetails.Sum(od => od.quantity) : 0
                        })
                        .OrderByDescending(x => x.TotalSales)
                        .ToList();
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
            int pages= Convert.ToInt16(Math.Ceiling((double)products.Count/(double)ProPerPage));
            ViewBag.NP = pages;
            ViewBag.Page = page;
            int skip= (page-1)*ProPerPage;
            products = products.Skip(skip).Take(ProPerPage).ToList();
            return View(products);
        }
        public ActionResult MiniCusProduct(int? id )
        {
            var products = db.Products.Include(p => p.Category).Where(p => p.image_url != null && p.product_id != id).Take(4);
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
            var cart = Session["Cart"] as List<Order_Details>;
            if (cart == null)
            {
                cart = new List<Order_Details>();
            }
            var existingItem = cart.FirstOrDefault(c => c.Product.product_id == productId);
            if (existingItem != null)
            {
                if(quantity!=1)
                    existingItem.quantity = quantity;
                existingItem.quantity+=quantity;
            }
            else
            {
                var pro = db.Products.Include(p => p.Category).FirstOrDefault(pr => pr.product_id == productId);
                cart.Add(new Order_Details { Product=pro, quantity=quantity, product_id=pro.product_id });
            }

            Session["Cart"] = cart;
            return PartialView("View");
        }
    }
}
