using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;

namespace TouristGuide.Controllers
{
    public class AttractionsController : Controller
    {
        private readonly AppDbContext _context;

        public AttractionsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Attractions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var attraction = await _context.Attractions
                .Include(a => a.City) // Подгружаем связанный город
                .FirstOrDefaultAsync(m => m.Id == id);

            if (attraction == null) return NotFound();

            return View(attraction);
        }
    }
}