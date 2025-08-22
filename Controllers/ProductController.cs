using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Machine_Test.Data;
using Machine_Test.Models;

namespace Machine_Test.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private const int PageSize = 5; // We can change page size

        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        //pagination
        public IActionResult Index(int page = 1, int pageSize = 5)
        {
            // total records count
            var totalRecords = _context.Products.Count();

            // fetch records for this page only
            var products = _context.Products
                                   .Include(p => p.Category)
                                   .OrderBy(p => p.ProductId)
                                   .Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToList();

            // calculate total pages
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(products);
        }

        //product details
        public IActionResult Details(int id)
        {
            var product = _context.Products
                                  .Include(p => p.Category) 
                                  .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // Create
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Product created!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        // Edit
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Product updated!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        // Delete
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductId == id);
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _context.Products.Find(id);
            _context.Products.Remove(product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}