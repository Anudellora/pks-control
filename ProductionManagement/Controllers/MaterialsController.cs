using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;
using ProductionManagement.Models;

namespace ProductionManagement.Controllers
{
    public class MaterialsController : Controller
    {
        private readonly AppDbContext _db;
        public MaterialsController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var materials = await _db.Materials.OrderBy(m => m.Name).ToListAsync();
            return View(materials);
        }

        public IActionResult Create() => View(new Material());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Material model)
        {
            if (!ModelState.IsValid) return View(model);

            _db.Materials.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Материал добавлен";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var material = await _db.Materials.FindAsync(id);
            if (material == null) return NotFound();
            return View(material);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Material model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            _db.Entry(model).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Материал обновлён";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Replenish(int id, decimal amount)
        {
            if (amount <= 0)
            {
                TempData["Error"] = "Количество пополнения должно быть больше 0";
                return RedirectToAction(nameof(Index));
            }
            var material = await _db.Materials.FindAsync(id);
            if (material == null) return NotFound();

            material.Quantity += amount;
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Добавлено {amount} {material.UnitOfMeasure} материала '{material.Name}'";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var material = await _db.Materials.FindAsync(id);
            if (material == null) return NotFound();

            var inUse = await _db.ProductMaterials.AnyAsync(pm => pm.MaterialId == id);
            if (inUse)
            {
                TempData["Error"] = "Нельзя удалить материал, который используется в продуктах";
                return RedirectToAction(nameof(Index));
            }
            _db.Materials.Remove(material);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Материал удалён";
            return RedirectToAction(nameof(Index));
        }
    }
}
