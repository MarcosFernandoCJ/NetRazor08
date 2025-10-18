using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult Index()
        {
            // Si no hay lista en sesión, inicializar con productos de ejemplo
            if (Session["Product"] == null)
            {
                List<Product> product = new List<Product>
                {
                    new Product { Id = 1, Name = "Laptop", Description = "Laptop potente", Price = 1500.00m, Stock = 5 },
                    new Product { Id = 2, Name = "Mouse", Description = "Mouse inalámbrico", Price = 25.50m, Stock = 50 },
                    new Product { Id = 3, Name = "Teclado", Description = "Teclado mecánico", Price = 80.00m, Stock = 20 }
                };
                Session["Product"] = product;
            }

            var productsFromSession = Session["Product"] as List<Product>;
            return View(productsFromSession);
        }

        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            var products = Session["Product"] as List<Product>;
            if (products == null) return HttpNotFound();

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return HttpNotFound();

            return View(product);
        }

        // GET: Product/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                var products = Session["Product"] as List<Product> ?? new List<Product>();

                // Asignar nuevo Id
                product.Id = (products.Count > 0) ? products.Max(p => p.Id) + 1 : 1;

                products.Add(product);

                Session["Product"] = products;

                return RedirectToAction("Index");
            }

            return View(product);
        }

        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            var products = Session["Product"] as List<Product>;
            if (products == null) return HttpNotFound();

            var product = products.FirstOrDefault(x => x.Id == id);
            if (product == null) return HttpNotFound();

            return View(product);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                var products = Session["Product"] as List<Product>;
                if (products == null) return HttpNotFound();

                var productToUpdate = products.FirstOrDefault(p => p.Id == product.Id);
                if (productToUpdate == null) return HttpNotFound();

                // Actualizar propiedades
                productToUpdate.Name = product.Name;
                productToUpdate.Description = product.Description;
                productToUpdate.Price = product.Price;
                productToUpdate.Stock = product.Stock;

                Session["Product"] = products;

                return RedirectToAction("Index");
            }

            return View(product);
        }

        // GET: Product/Delete/5
        public ActionResult Delete(int id)
        {
            var products = Session["Product"] as List<Product>;
            if (products == null) return HttpNotFound();

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return HttpNotFound();

            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var products = Session["Product"] as List<Product>;
            if (products == null) return HttpNotFound();

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return HttpNotFound();

            products.Remove(product);
            Session["Product"] = products;

            return RedirectToAction("Index");
        }
    }
}
