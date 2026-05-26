using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;

namespace TouristGuide.Controllers
{
    public class CitiesController : Controller
    {
        private readonly AppDbContext _context;

        public CitiesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Cities (Главная страница со списком и поиском)
        public async Task<IActionResult> Index(string? searchString)
        {
            var cities = await _context.Cities.ToListAsync();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var query = searchString.Trim();
                cities = cities
                    .Where(c => c.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewData["CurrentFilter"] = searchString;
            return View(cities);
        }

        // GET: Cities/Details/5 (Информация о городе)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var city = await _context.Cities
                .Include(c => c.Attractions) // Жадная загрузка достопримечательностей
                .FirstOrDefaultAsync(m => m.Id == id);

            if (city == null) return NotFound();

            return View(city);
        }
    }
}