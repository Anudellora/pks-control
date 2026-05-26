using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;
using ProductionManagement.Models;

namespace ProductionManagement.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _db;
        public ProductsController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index(string? category, string? search)
        {
            var query = _db.Products.AsQueryable();
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(p => p.Category == category);
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search));

            ViewBag.Categories = await _db.Products
                .Where(p => p.Category != null)
                .Select(p => p.Category!).Distinct().OrderBy(c => c).ToListAsync();
            ViewBag.CurrentCategory = category;
            ViewBag.CurrentSearch = search;

            return View(await query.OrderBy(p => p.Name).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Materials = await _db.Materials.OrderBy(m => m.Name).ToListAsync();
            return View(new Product());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product model,
            [FromForm] int[] MaterialIds,
            [FromForm] decimal[] QuantitiesNeeded)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Materials = await _db.Materials.OrderBy(m => m.Name).ToListAsync();
                return View(model);
            }

            _db.Products.Add(model);
            await _db.SaveChangesAsync();

            for (int i = 0; i < MaterialIds.Length; i++)
            {
                if (QuantitiesNeeded[i] <= 0) continue;
                _db.ProductMaterials.Add(new ProductMaterial
                {
                    ProductId = model.Id,
                    MaterialId = MaterialIds[i],
                    QuantityNeeded = QuantitiesNeeded[i]
                });
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = "Продукт создан";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _db.Products
                .Include(p => p.ProductMaterials).ThenInclude(pm => pm.Material)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            ViewBag.Materials = await _db.Materials.OrderBy(m => m.Name).ToListAsync();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product model,
            [FromForm] int[] MaterialIds,
            [FromForm] decimal[] QuantitiesNeeded)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                ViewBag.Materials = await _db.Materials.OrderBy(m => m.Name).ToListAsync();
                return View(model);
            }

            _db.Entry(model).State = EntityState.Modified;

            // Удаляем старые связи и добавляем новые
            var oldLinks = _db.ProductMaterials.Where(pm => pm.ProductId == id);
            _db.ProductMaterials.RemoveRange(oldLinks);

            for (int i = 0; i < MaterialIds.Length; i++)
            {
                if (QuantitiesNeeded[i] <= 0) continue;
                _db.ProductMaterials.Add(new ProductMaterial
                {
                    ProductId = model.Id,
                    MaterialId = MaterialIds[i],
                    QuantityNeeded = QuantitiesNeeded[i]
                });
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "Продукт обновлён";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            var hasOrders = await _db.WorkOrders.AnyAsync(wo => wo.ProductId == id && wo.Status != "Cancelled");
            if (hasOrders)
            {
                TempData["Error"] = "Нельзя удалить продукт с активными заказами";
                return RedirectToAction(nameof(Index));
            }

            var links = _db.ProductMaterials.Where(pm => pm.ProductId == id);
            _db.ProductMaterials.RemoveRange(links);
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Продукт удалён";
            return RedirectToAction(nameof(Index));
        }
    }
}
