using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuiviProPlus.Data;
using SuiviProPlus.Models.Entities;
using SuiviProPlus.Models.ViewModels;

namespace SuiviProPlus.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<Utilisateur> _userManager;

        public DashboardController(AppDbContext context, UserManager<Utilisateur> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Company()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Auth");

            if (!user.IsValidated && !await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return View("NotValidated");
            }

            var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            // Enterprise Stats
            var depensesMois = await _context.Depenses
                .Where(d => d.Type == TypeDepense.ENTREPRISE && d.Date >= startOfMonth && d.Statut == StatutDepense.VALIDEE)
                .ToListAsync();

            var totalBudget = await _context.Budgets
                .Where(b => b.Type == BudgetType.ENTREPRISE)
                .SumAsync(b => b.MontantPrevu);

             var budgets = await _context.Budgets
                .Include(b => b.Service)
                .Where(b => b.Type == BudgetType.ENTREPRISE)
                .ToListAsync();

            var viewModel = new DashboardViewModel
            {
                TotalDepensesMois = depensesMois.Sum(d => d.Montant),
                TotalRevenusMois = 0, // Not tracking company revenue yet or maybe later
                SoldeTotal = totalBudget - (await _context.Budgets.Where(b => b.Type == BudgetType.ENTREPRISE).SumAsync(b => b.MontantConsomme)),
                BudgetsDepassesCount = budgets.Count(b => b.MontantConsomme > b.MontantPrevu),
                DernieresDepenses = await _context.Depenses
                    .Include(d => d.Categorie)
                    .Include(d => d.Utilisateur)
                    .Where(d => d.Type == TypeDepense.ENTREPRISE)
                    .OrderByDescending(d => d.Date)
                    .Take(5)
                    .ToListAsync()
            };

            // Chart Data
             for (int i = 5; i >= 0; i--)
            {
                var date = DateTime.Now.AddMonths(-i);
                var monthStart = new DateTime(date.Year, date.Month, 1);
                var monthEnd = monthStart.AddMonths(1).AddDays(-1);

                viewModel.ChartLabels.Add(date.ToString("MMM"));
                
                var dep = await _context.Depenses
                    .Where(d => d.Type == TypeDepense.ENTREPRISE && d.Date >= monthStart && d.Date <= monthEnd && d.Statut == StatutDepense.VALIDEE)
                    .SumAsync(d => d.Montant);
                viewModel.ChartDataDepenses.Add(dep);
                viewModel.ChartDataRevenus.Add(0); // Placeholder
            }
            
            // Pie Data
            var depenseByCat = depensesMois
                .GroupBy(d => d.Categorie?.Nom ?? "Autre")
                .Select(g => new { Cat = g.Key, Total = g.Sum(d => d.Montant) })
                .ToList();

            viewModel.PieLabels = depenseByCat.Select(x => x.Cat).ToList();
            viewModel.PieData = depenseByCat.Select(x => x.Total).ToList();

            return View(viewModel);
        }
    }
}
