using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;

namespace ProductionManagement.Controllers.Api
{
    [ApiController]
    [Route("api/lines")]
    public class LinesApiController : ControllerBase
    {
        private readonly AppDbContext _db;
        public LinesApiController(AppDbContext db) => _db = db;

        // GET /api/lines?available=true
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool available = false)
        {
            var query = _db.ProductionLines.AsQueryable();
            if (available)
                query = query.Where(l => l.Status == "Active" && l.CurrentWorkOrderId == null);

            var list = await query.Select(l => new
            {
                l.Id, l.Name, l.Status, l.EfficiencyFactor, l.CurrentWorkOrderId
            }).ToListAsync();

            return Ok(list);
        }

        // PUT /api/lines/{id}/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateLineStatusDto dto)
        {
            if (dto.Status != "Active" && dto.Status != "Stopped")
                return BadRequest(new { error = "Статус должен быть 'Active' или 'Stopped'" });

            var line = await _db.ProductionLines.FindAsync(id);
            if (line == null) return NotFound(new { error = "Линия не найдена" });

            line.Status = dto.Status;
            if (dto.Status == "Stopped") line.CurrentWorkOrderId = null;
            await _db.SaveChangesAsync();
            return Ok(new { line.Id, line.Name, line.Status });
        }

        // GET /api/lines/{id}/schedule
        [HttpGet("{id}/schedule")]
        public async Task<IActionResult> GetSchedule(int id)
        {
            var line = await _db.ProductionLines.FindAsync(id);
            if (line == null) return NotFound(new { error = "Линия не найдена" });

            var orders = await _db.WorkOrders
                .Where(wo => wo.ProductionLineId == id && wo.Status != "Cancelled")
                .Include(wo => wo.Product)
                .OrderBy(wo => wo.StartDate)
                .Select(wo => new
                {
                    wo.Id, wo.Quantity, wo.StartDate, wo.EstimatedEndDate,
                    wo.Status, wo.ProgressPercent,
                    productName = wo.Product!.Name
                }).ToListAsync();

            return Ok(orders);
        }
    }

    public record UpdateLineStatusDto(string Status);
}
