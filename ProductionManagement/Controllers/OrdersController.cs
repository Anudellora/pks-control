using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;
using ProductionManagement.Models;

namespace ProductionManagement.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext _db;
        public OrdersController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index(string? status)
        {
            var query = _db.WorkOrders
                .Include(wo => wo.Product)
                .Include(wo => wo.ProductionLine)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(wo => wo.Status == status);

            ViewBag.CurrentStatus = status;
            return View(await query.OrderByDescending(wo => wo.StartDate).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Products = await _db.Products.OrderBy(p => p.Name).ToListAsync();
            ViewBag.Lines = await _db.ProductionLines
                .Where(l => l.Status == "Active")
                .OrderBy(l => l.Name).ToListAsync();
            return View(new WorkOrder { StartDate = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkOrder model)
        {
            ModelState.Remove("Status");
            ModelState.Remove("EstimatedEndDate");

            if (!ModelState.IsValid)
            {
                ViewBag.Products = await _db.Products.OrderBy(p => p.Name).ToListAsync();
                ViewBag.Lines = await _db.ProductionLines.Where(l => l.Status == "Active").OrderBy(l => l.Name).ToListAsync();
                return View(model);
            }

            var product = await _db.Products
                .Include(p => p.ProductMaterials).ThenInclude(pm => pm.Material)
                .FirstOrDefaultAsync(p => p.Id == model.ProductId);
            if (product == null)
            {
                ModelState.AddModelError("ProductId", "Продукт не найден");
                ViewBag.Products = await _db.Products.OrderBy(p => p.Name).ToListAsync();
                ViewBag.Lines = await _db.ProductionLines.Where(l => l.Status == "Active").OrderBy(l => l.Name).ToListAsync();
                return View(model);
            }

            // Проверка материалов
            foreach (var pm in product.ProductMaterials)
            {
                var needed = pm.QuantityNeeded * model.Quantity;
                if (pm.Material!.Quantity < needed)
                {
                    ModelState.AddModelError("",
                        $"Недостаточно '{pm.Material.Name}': нужно {needed} {pm.Material.UnitOfMeasure}, в наличии {pm.Material.Quantity}");
                }
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Products = await _db.Products.OrderBy(p => p.Name).ToListAsync();
                ViewBag.Lines = await _db.ProductionLines.Where(l => l.Status == "Active").OrderBy(l => l.Name).ToListAsync();
                return View(model);
            }

            float efficiency = 1.0f;
            if (model.ProductionLineId.HasValue)
            {
                var line = await _db.ProductionLines.FindAsync(model.ProductionLineId.Value);
                if (line != null) efficiency = line.EfficiencyFactor;
            }

            var totalMinutes = (product.ProductionTimePerUnit * model.Quantity) / efficiency;
            model.EstimatedEndDate = model.StartDate.AddMinutes(totalMinutes);
            model.Status = "Pending";

            _db.WorkOrders.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Заказ создан";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Launch(int id)
        {
            var order = await _db.WorkOrders.Include(wo => wo.ProductionLine).FirstOrDefaultAsync(wo => wo.Id == id);
            if (order == null) return NotFound();
            if (order.Status != "Pending")
            {
                TempData["Error"] = "Запустить можно только заказ в статусе 'Ожидание'";
                return RedirectToAction(nameof(Index));
            }
            if (order.ProductionLineId == null)
            {
                TempData["Error"] = "Для запуска необходимо назначить производственную линию";
                return RedirectToAction(nameof(Index));
            }
            if (order.ProductionLine?.Status != "Active")
            {
                TempData["Error"] = "Производственная линия остановлена";
                return RedirectToAction(nameof(Index));
            }

            order.Status = "InProgress";
            order.StartDate = DateTime.UtcNow;
            var line = order.ProductionLine!;
            line.CurrentWorkOrderId = order.Id;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Заказ запущен в производство";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var order = await _db.WorkOrders.FindAsync(id);
            if (order == null) return NotFound();
            if (order.Status == "Completed")
            {
                TempData["Error"] = "Нельзя отменить завершённый заказ";
                return RedirectToAction(nameof(Index));
            }

            order.Status = "Cancelled";

            var line = await _db.ProductionLines.FirstOrDefaultAsync(l => l.CurrentWorkOrderId == id);
            if (line != null) line.CurrentWorkOrderId = null;

            await _db.SaveChangesAsync();
            TempData["Success"] = "Заказ отменён";
            return RedirectToAction(nameof(Index));
        }
    }
}
