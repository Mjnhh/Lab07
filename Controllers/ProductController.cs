using Lab07.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Lab07.Controllers
{
    [Authorize(Roles = "Admin,Staff")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _hosting;

        public ProductController(AppDbContext context, IWebHostEnvironment hosting)
        {
            _context = context;
            _hosting = hosting;
        }

        public IActionResult Index(int page = 1)
        {
            int pageSize = 5;
            var query = _context.Products.Include(p => p.Category);
            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var products = query.OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            return View(products);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Product p, IFormFile? FHinh)
        {
            if (ModelState.IsValid)
            {
                if (FHinh != null)
                {
                    string filename = Guid.NewGuid().ToString() + Path.GetExtension(FHinh.FileName);
                    string path = Path.Combine(_hosting.WebRootPath, "images", filename);
                    using var fs = new FileStream(path, FileMode.Create);
                    await FHinh.CopyToAsync(fs);
                    p.Image = filename;
                }
                _context.Products.Add(p);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", p.CategoryId);
            return View(p);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var p = _context.Products.Find(id);
            if (p == null) return NotFound();
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", p.CategoryId);
            return View(p);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(Product p, IFormFile? FHinh)
        {
            if (ModelState.IsValid)
            {
                if (FHinh != null)
                {
                    string filename = Guid.NewGuid().ToString() + Path.GetExtension(FHinh.FileName);
                    string path = Path.Combine(_hosting.WebRootPath, "images", filename);
                    using var fs = new FileStream(path, FileMode.Create);
                    await FHinh.CopyToAsync(fs);
                    p.Image = filename;
                }
                _context.Products.Update(p);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", p.CategoryId);
            return View(p);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var p = _context.Products.Include(x => x.Category).FirstOrDefault(x => x.Id == id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            var p = _context.Products.Find(id);
            if (p != null)
            {
                _context.Products.Remove(p);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
