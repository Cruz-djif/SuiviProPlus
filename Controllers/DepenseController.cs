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
    public class DepenseController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<Utilisateur> _userManager;

        public DepenseController(AppDbContext context, UserManager<Utilisateur> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Personnel()
        {
            var user = await _userManager.GetUserAsync(User);
            var depenses = await _context.Depenses
                .Include(d => d.Categorie)
                .Include(d => d.Compte) // Include Compte for display
                .Where(d => d.UtilisateurId == user.Id && d.Type == TypeDepense.PERSONNEL)
                .OrderByDescending(d => d.Date)
                .ToListAsync();

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Nom");
            ViewBag.Comptes = new SelectList(await _context.Comptes.Where(c => c.UtilisateurId == user.Id).ToListAsync(), "Id", "Nom");
            return View(depenses);
        }

        public async Task<IActionResult> Entreprise()
        {
            var depenses = await _context.Depenses
                .Include(d => d.Categorie)
                .Include(d => d.Utilisateur)
                .Include(d => d.Budget)
                .Where(d => d.Type == TypeDepense.ENTREPRISE)
                .OrderByDescending(d => d.Date)
                .ToListAsync();

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Nom");
            ViewBag.Budgets = new SelectList(await _context.Budgets.ToListAsync(), "Id", "Libelle");
            
            return View(depenses);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Depense depense)
        {
             var user = await _userManager.GetUserAsync(User);
             depense.UtilisateurId = user.Id;
             depense.Date = DateTime.Now;

             // Only validate what is needed.
             // If personnel, budgetId might be null.
             if (depense.Type == TypeDepense.PERSONNEL) {
                 if (depense.CompteId == null) {
                     ModelState.AddModelError("CompteId", "Veuillez sélectionner un compte.");
                 }
                 depense.Statut = StatutDepense.VALIDEE; // Auto validate personal
             } 
             else {
                 depense.Statut = StatutDepense.EN_ATTENTE;
             }
             
             ModelState.Remove("UtilisateurId");
             ModelState.Remove("Utilisateur");

             if (ModelState.IsValid)
             {
                 _context.Add(depense);
                 
                 // Update account balance if personnel and Validated
                 if (depense.Type == TypeDepense.PERSONNEL && depense.CompteId != null)
                 {
                     var compte = await _context.Comptes.FindAsync(depense.CompteId);
                     if (compte != null) {
                         compte.Solde -= depense.Montant;
                         _context.Update(compte);
                     }
                 }
                 
                 await _context.SaveChangesAsync();

                 TempData["Success"] = "Dépense enregistrée.";
                 return RedirectToAction(depense.Type == TypeDepense.PERSONNEL ? nameof(Personnel) : nameof(Entreprise));
             }
             
             TempData["Error"] = "Erreur validation.";
             return RedirectToAction(depense.Type == TypeDepense.PERSONNEL ? nameof(Personnel) : nameof(Entreprise));
        }
        
        // Approve/Reject for Enterprise
        [HttpPost]
        [Authorize(Roles = "Admin,Comptable")]
        public async Task<IActionResult> UpdateStatus(int id, StatutDepense statut)
        {
            var depense = await _context.Depenses.FindAsync(id);
            if (depense == null) return NotFound();

            depense.Statut = statut;
            await _context.SaveChangesAsync();
            
            return RedirectToAction(nameof(Entreprise));
        }
    }
}
