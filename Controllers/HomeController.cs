using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuiviProPlus.Data;
using SuiviProPlus.Models;
using SuiviProPlus.Models.Entities;
using SuiviProPlus.Models.ViewModels;

namespace SuiviProPlus.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<Utilisateur> _userManager;

    public HomeController(AppDbContext context, UserManager<Utilisateur> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login", "Auth");
        
        var userId = user.Id;
        var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        // Fetch data - Only Personal for Dashboard Stats
        var depensesMois = await _context.Depenses
            .Where(d => d.UtilisateurId == userId && d.Date >= startOfMonth && d.Type == TypeDepense.PERSONNEL) // Enforce Personal
            .ToListAsync();
            
        var revenusMois = await _context.Revenus
            .Where(r => r.UtilisateurId == userId && r.Date >= startOfMonth)
            .ToListAsync();

        var budgets = await _context.Budgets
            .Include(b => b.Service)
            .Where(b => b.UtilisateurId == userId && b.Type == BudgetType.PERSONNEL) // Enforce Personal Budgets
            .ToListAsync();

        var categories = await _context.Categories.ToListAsync();

        var viewModel = new DashboardViewModel
        {
            TotalDepensesMois = depensesMois.Sum(d => d.Montant),
            TotalRevenusMois = revenusMois.Sum(r => r.Montant),
            SoldeTotal = (await _context.Comptes.Where(c => c.UtilisateurId == userId).SumAsync(c => c.Solde)),
            BudgetsDepassesCount = budgets.Count(b => b.MontantConsomme > b.MontantPrevu),
            DernieresDepenses = await _context.Depenses
                .Include(d => d.Categorie)
                .Where(d => d.UtilisateurId == userId && d.Type == TypeDepense.PERSONNEL) // Enforce Personal
                .OrderByDescending(d => d.Date)
                .Take(5)
                .ToListAsync()
        };

        // Prepare Chart Data (Last 6 months)
        for (int i = 5; i >= 0; i--)
        {
            var date = DateTime.Now.AddMonths(-i);
            var monthStart = new DateTime(date.Year, date.Month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);

            viewModel.ChartLabels.Add(date.ToString("MMM"));
            
            var dep = await _context.Depenses
                .Where(d => d.UtilisateurId == userId && d.Date >= monthStart && d.Date <= monthEnd)
                .SumAsync(d => d.Montant);
            viewModel.ChartDataDepenses.Add(dep);

            var rev = await _context.Revenus
                .Where(r => r.UtilisateurId == userId && r.Date >= monthStart && r.Date <= monthEnd)
                .SumAsync(r => r.Montant);
            viewModel.ChartDataRevenus.Add(rev);
        }

        // Pie Data (Categories)
        var depenseByCat = depensesMois
            .GroupBy(d => d.Categorie?.Nom ?? "Autre")
            .Select(g => new { Cat = g.Key, Total = g.Sum(d => d.Montant) })
            .ToList();

        viewModel.PieLabels = depenseByCat.Select(x => x.Cat).ToList();
        viewModel.PieData = depenseByCat.Select(x => x.Total).ToList();

        return View(viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
