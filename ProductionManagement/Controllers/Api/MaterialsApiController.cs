using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;
using ProductionManagement.Models;

namespace ProductionManagement.Controllers.Api
{
    [ApiController]
    [Route("api/materials")]
    public class MaterialsApiController : ControllerBase
    {
        private readonly AppDbContext _db;
        public MaterialsApiController(AppDbContext db) => _db = db;

        // GET /api/materials?low_stock=true
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool low_stock = false)
        {
            var query = _db.Materials.AsQueryable();
            if (low_stock)
                query = query.Where(m => m.Quantity <= m.MinimalStock);

            var list = await query.Select(m => new
            {
                m.Id, m.Name, m.Quantity, m.UnitOfMeasure, m.MinimalStock,
                isLowStock = m.Quantity <= m.MinimalStock
            }).ToListAsync();

            return Ok(list);
        }

        // POST /api/materials
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMaterialDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { error = "Название обязательно" });
            if (dto.Quantity < 0)
                return BadRequest(new { error = "Количество не может быть отрицательным" });
            if (dto.MinStock < 0)
                return BadRequest(new { error = "Минимальный запас не может быть отрицательным" });
            if (string.IsNullOrWhiteSpace(dto.Unit))
                return BadRequest(new { error = "Единица измерения обязательна" });

            var material = new Material
            {
                Name = dto.Name.Trim(),
                Quantity = dto.Quantity,
                UnitOfMeasure = dto.Unit.Trim(),
                MinimalStock = dto.MinStock
            };
            _db.Materials.Add(material);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = material.Id }, material);
        }

        // PUT /api/materials/{id}/stock
        [HttpPut("{id}/stock")]
        public async Task<IActionResult> UpdateStock(int id, [FromBody] UpdateStockDto dto)
        {
            var material = await _db.Materials.FindAsync(id);
            if (material == null) return NotFound(new { error = "Материал не найден" });

            if (dto.Amount < 0)
                return BadRequest(new { error = "Количество не может быть отрицательным" });

            material.Quantity = dto.Amount;
            await _db.SaveChangesAsync();
            return Ok(new { material.Id, material.Name, material.Quantity, material.UnitOfMeasure });
        }
    }

    public record CreateMaterialDto(string Name, decimal Quantity, string Unit, decimal MinStock);
    public record UpdateStockDto(decimal Amount);
}
