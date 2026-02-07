using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuiviProPlus.Data;

namespace SuiviProPlus.Controllers
{
    [Authorize]
    public class HistoriqueController : Controller
    {
        private readonly AppDbContext _context;

        public HistoriqueController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Historiques.OrderByDescending(h => h.Date).Take(100).ToListAsync());
        }
    }
}
