using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionManagement.Data;
using ProductionManagement.Models;

namespace ProductionManagement.Controllers.Api
{
    [ApiController]
    [Route("api/products")]
    public class ProductsApiController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProductsApiController(AppDbContext db) => _db = db;

        // GET /api/products?category=Корпуса
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? category = null)
        {
            var query = _db.Products.AsQueryable();
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(p => p.Category == category);

            var list = await query.Select(p => new
            {
                p.Id, p.Name, p.Description, p.Category,
                p.MinimalStock, p.ProductionTimePerUnit, p.Specifications
            }).ToListAsync();

            return Ok(list);
        }

        // GET /api/products/{id}/materials
        [HttpGet("{id}/materials")]
        public async Task<IActionResult> GetMaterials(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound(new { error = "Продукт не найден" });

            var materials = await _db.ProductMaterials
                .Where(pm => pm.ProductId == id)
                .Include(pm => pm.Material)
                .Select(pm => new
                {
                    pm.MaterialId,
                    materialName = pm.Material!.Name,
                    pm.QuantityNeeded,
                    unit = pm.Material.UnitOfMeasure
                }).ToListAsync();

            return Ok(materials);
        }

        // POST /api/products
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { error = "Название продукта обязательно" });
            if (dto.ProdTime < 1)
                return BadRequest(new { error = "Время производства должно быть не менее 1 минуты" });

            var product = new Product
            {
                Name = dto.Name.Trim(),
                ProductionTimePerUnit = dto.ProdTime,
                Category = dto.Category?.Trim(),
                MinimalStock = 0
            };
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = product.Id }, product);
        }
    }

    public record CreateProductDto(string Name, int ProdTime, string? Category);
}
