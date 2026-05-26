using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;
using ProductionManagement.Models;

namespace ProductionManagement.Controllers
{
    public class LinesController : Controller
    {
        private readonly AppDbContext _db;
        public LinesController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var lines = await _db.ProductionLines
                .Include(l => l.CurrentWorkOrder).ThenInclude(wo => wo!.Product)
                .Include(l => l.WorkOrders.Where(wo => wo.Status != "Cancelled" && wo.Status != "Completed"))
                .OrderBy(l => l.Name)
                .ToListAsync();
            return View(lines);
        }

        public IActionResult Create() => View(new ProductionLine());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductionLine model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.ProductionLines.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Линия создана";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var line = await _db.ProductionLines.FindAsync(id);
            if (line == null) return NotFound();
            return View(line);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductionLine model)
        {
            if (id != model.Id) return BadRequest();
            ModelState.Remove("CurrentWorkOrder");
            if (!ModelState.IsValid) return View(model);

            var existing = await _db.ProductionLines.FindAsync(id);
            if (existing == null) return NotFound();
            existing.Name = model.Name;
            existing.Status = model.Status;
            existing.EfficiencyFactor = model.EfficiencyFactor;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Линия обновлена";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetStatus(int id, string status)
        {
            if (status != "Active" && status != "Stopped")
            {
                TempData["Error"] = "Недопустимый статус";
                return RedirectToAction(nameof(Index));
            }
            var line = await _db.ProductionLines.FindAsync(id);
            if (line == null) return NotFound();

            line.Status = status;
            if (status == "Stopped")
            {
                // Перевести текущий заказ обратно в Pending
                if (line.CurrentWorkOrderId.HasValue)
                {
                    var order = await _db.WorkOrders.FindAsync(line.CurrentWorkOrderId.Value);
                    if (order != null && order.Status == "InProgress") order.Status = "Pending";
                    line.CurrentWorkOrderId = null;
                }
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = status == "Active" ? "Линия запущена" : "Линия остановлена";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetEfficiency(int id, float factor)
        {
            if (factor < 0.5f || factor > 2.0f)
            {
                TempData["Error"] = "Коэффициент эффективности должен быть от 0.5 до 2.0";
                return RedirectToAction(nameof(Index));
            }
            var line = await _db.ProductionLines.FindAsync(id);
            if (line == null) return NotFound();

            line.EfficiencyFactor = factor;
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Коэффициент эффективности изменён на {factor}";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Schedule(int id)
        {
            var line = await _db.ProductionLines.FindAsync(id);
            if (line == null) return NotFound();

            var orders = await _db.WorkOrders
                .Where(wo => wo.ProductionLineId == id && wo.Status != "Cancelled")
                .Include(wo => wo.Product)
                .OrderBy(wo => wo.StartDate)
                .ToListAsync();

            ViewBag.Line = line;
            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RescheduleOrder(int orderId, DateTime newStartDate)
        {
            var order = await _db.WorkOrders.Include(wo => wo.Product).FirstOrDefaultAsync(wo => wo.Id == orderId);
            if (order == null) return NotFound();
            if (order.Status == "Completed" || order.Status == "Cancelled")
            {
                TempData["Error"] = "Нельзя перенести завершённый или отменённый заказ";
                return RedirectToAction(nameof(Schedule), new { id = order.ProductionLineId });
            }

            float efficiency = 1.0f;
            if (order.ProductionLineId.HasValue)
            {
                var line = await _db.ProductionLines.FindAsync(order.ProductionLineId.Value);
                if (line != null) efficiency = line.EfficiencyFactor;
            }
            var totalMinutes = (order.Product!.ProductionTimePerUnit * order.Quantity) / efficiency;

            order.StartDate = newStartDate;
            order.EstimatedEndDate = newStartDate.AddMinutes(totalMinutes);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Сроки перенесены";
            return RedirectToAction(nameof(Schedule), new { id = order.ProductionLineId });
        }
    }
}
