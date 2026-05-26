using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;

namespace ProductionManagement.Controllers.Api
{
    [ApiController]
    [Route("api/calculate")]
    public class CalculateApiController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CalculateApiController(AppDbContext db) => _db = db;

        // POST /api/calculate/production
        [HttpPost("production")]
        public async Task<IActionResult> CalculateProduction([FromBody] CalcProductionDto dto)
        {
            if (dto.Quantity < 1)
                return BadRequest(new { error = "Количество должно быть не менее 1" });

            var product = await _db.Products.FindAsync(dto.ProductId);
            if (product == null)
                return BadRequest(new { error = "Продукт не найден" });

            float efficiency = 1.0f;
            if (dto.LineId.HasValue)
            {
                var line = await _db.ProductionLines.FindAsync(dto.LineId.Value);
                if (line != null) efficiency = line.EfficiencyFactor;
            }

            var totalMinutes = (product.ProductionTimePerUnit * dto.Quantity) / efficiency;
            var hours = (int)(totalMinutes / 60);
            var minutes = (int)(totalMinutes % 60);

            return Ok(new
            {
                productName = product.Name,
                quantity = dto.Quantity,
                efficiency,
                totalMinutes = Math.Round(totalMinutes, 2),
                formatted = $"{hours} ч {minutes} мин",
                estimatedEnd = DateTime.UtcNow.AddMinutes(totalMinutes)
            });
        }
    }

    public record CalcProductionDto(int ProductId, int Quantity, int? LineId);
}
