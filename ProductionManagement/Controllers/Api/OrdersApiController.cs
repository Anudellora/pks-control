using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;
using ProductionManagement.Models;

namespace ProductionManagement.Controllers.Api
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersApiController : ControllerBase
    {
        private readonly AppDbContext _db;
        public OrdersApiController(AppDbContext db) => _db = db;

        // GET /api/orders?status=active&date=today
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? status = null, [FromQuery] string? date = null)
        {
            var query = _db.WorkOrders.Include(wo => wo.Product).Include(wo => wo.ProductionLine).AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                var normalized = status.ToLower();
                if (normalized == "active")
                    query = query.Where(wo => wo.Status == "InProgress" || wo.Status == "Pending");
                else
                {
                    var statusMap = new Dictionary<string, string>
                    {
                        { "pending", "Pending" }, { "inprogress", "InProgress" },
                        { "completed", "Completed" }, { "cancelled", "Cancelled" }
                    };
                    if (statusMap.TryGetValue(normalized, out var mapped))
                        query = query.Where(wo => wo.Status == mapped);
                }
            }

            if (date?.ToLower() == "today")
            {
                var today = DateTime.UtcNow.Date;
                query = query.Where(wo => wo.StartDate.Date == today || wo.EstimatedEndDate.Date == today);
            }

            var list = await query.OrderByDescending(wo => wo.StartDate).Select(wo => new
            {
                wo.Id, wo.Quantity, wo.StartDate, wo.EstimatedEndDate, wo.Status, wo.ProgressPercent,
                productName = wo.Product!.Name,
                lineName = wo.ProductionLine != null ? wo.ProductionLine.Name : null
            }).ToListAsync();

            return Ok(list);
        }

        // POST /api/orders
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
        {
            if (dto.Quantity < 1)
                return BadRequest(new { error = "Количество должно быть не менее 1" });

            var product = await _db.Products
                .Include(p => p.ProductMaterials).ThenInclude(pm => pm.Material)
                .FirstOrDefaultAsync(p => p.Id == dto.ProductId);
            if (product == null)
                return BadRequest(new { error = "Продукт не найден" });

            // Проверка материалов
            var materialErrors = new List<string>();
            foreach (var pm in product.ProductMaterials)
            {
                var needed = pm.QuantityNeeded * dto.Quantity;
                if (pm.Material!.Quantity < needed)
                    materialErrors.Add($"Недостаточно '{pm.Material.Name}': нужно {needed} {pm.Material.UnitOfMeasure}, в наличии {pm.Material.Quantity}");
            }
            if (materialErrors.Any())
                return UnprocessableEntity(new { error = "Недостаточно материалов", details = materialErrors });

            ProductionLine? line = null;
            if (dto.LineId.HasValue)
            {
                line = await _db.ProductionLines.FindAsync(dto.LineId.Value);
                if (line == null)
                    return BadRequest(new { error = "Производственная линия не найдена" });
                if (line.Status != "Active")
                    return BadRequest(new { error = "Линия остановлена и не может принять заказ" });
            }

            float efficiency = line?.EfficiencyFactor ?? 1.0f;
            var totalMinutes = (product.ProductionTimePerUnit * dto.Quantity) / efficiency;
            var startDate = DateTime.UtcNow;
            var endDate = startDate.AddMinutes(totalMinutes);

            var order = new WorkOrder
            {
                ProductId = dto.ProductId,
                ProductionLineId = dto.LineId,
                Quantity = dto.Quantity,
                StartDate = startDate,
                EstimatedEndDate = endDate,
                Status = "Pending"
            };
            _db.WorkOrders.Add(order);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetDetails), new { id = order.Id }, new
            {
                order.Id, order.Status, order.StartDate, order.EstimatedEndDate,
                estimatedMinutes = totalMinutes
            });
        }

        // PUT /api/orders/{id}/progress
        [HttpPut("{id}/progress")]
        public async Task<IActionResult> UpdateProgress(int id, [FromBody] UpdateProgressDto dto)
        {
            if (dto.Percent < 0 || dto.Percent > 100)
                return BadRequest(new { error = "Прогресс должен быть от 0 до 100" });

            var order = await _db.WorkOrders.FindAsync(id);
            if (order == null) return NotFound(new { error = "Заказ не найден" });
            if (order.Status == "Cancelled" || order.Status == "Completed")
                return BadRequest(new { error = "Нельзя обновить прогресс завершённого или отменённого заказа" });

            order.ProgressPercent = dto.Percent;
            if (dto.Percent == 100) order.Status = "Completed";
            else if (dto.Percent > 0 && order.Status == "Pending") order.Status = "InProgress";

            await _db.SaveChangesAsync();
            return Ok(new { order.Id, order.ProgressPercent, order.Status });
        }

        // GET /api/orders/{id}/details
        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var order = await _db.WorkOrders
                .Include(wo => wo.Product).ThenInclude(p => p!.ProductMaterials).ThenInclude(pm => pm.Material)
                .Include(wo => wo.ProductionLine)
                .FirstOrDefaultAsync(wo => wo.Id == id);

            if (order == null) return NotFound(new { error = "Заказ не найден" });

            return Ok(new
            {
                order.Id, order.Quantity, order.StartDate, order.EstimatedEndDate,
                order.Status, order.ProgressPercent,
                product = new { order.Product!.Id, order.Product.Name, order.Product.ProductionTimePerUnit },
                line = order.ProductionLine == null ? null : new
                {
                    order.ProductionLine.Id, order.ProductionLine.Name,
                    order.ProductionLine.EfficiencyFactor, order.ProductionLine.Status
                },
                materials = order.Product.ProductMaterials.Select(pm => new
                {
                    pm.Material!.Name, pm.Material.UnitOfMeasure,
                    neededPerUnit = pm.QuantityNeeded,
                    neededTotal = pm.QuantityNeeded * order.Quantity
                })
            });
        }
    }

    public record CreateOrderDto(int ProductId, int Quantity, int? LineId);
    public record UpdateProgressDto(int Percent);
}
