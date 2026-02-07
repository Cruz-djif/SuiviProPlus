using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SuiviProPlus.Data;
using SuiviProPlus.Models.Entities;

namespace SuiviProPlus.Controllers
{
    [Authorize]
    public class BudgetController : Controller
    {
        private readonly AppDbContext _context;

        public BudgetController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var budgets = await _context.Budgets
                .Include(b => b.Service)
                .ToListAsync();
            
            ViewBag.Services = new SelectList(await _context.Services.ToListAsync(), "Id", "Nom");
            return View(budgets);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Budget budget)
        {
            budget.Type = BudgetType.ENTREPRISE; // Default
            _context.Add(budget);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
