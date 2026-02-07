using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuiviProPlus.Data;
using SuiviProPlus.Models.Entities;

namespace SuiviProPlus.Controllers
{
    [Authorize]
    public class CompteController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<Utilisateur> _userManager;

        public CompteController(AppDbContext context, UserManager<Utilisateur> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var comptes = await _context.Comptes
                .Where(c => c.UtilisateurId == user.Id)
                .ToListAsync();
            return View(comptes);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Compte compte)
        {
            var user = await _userManager.GetUserAsync(User);
            compte.UtilisateurId = user.Id;
            ModelState.Remove("UtilisateurId");
            ModelState.Remove("Utilisateur");

            if (ModelState.IsValid)
            {
                _context.Add(compte);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Compte ajouté avec succès !";
            }
            else
            {
               TempData["Error"] = "Erreur lors de l'ajout.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
             var compte = await _context.Comptes.FindAsync(id);
             if (compte != null) {
                 _context.Comptes.Remove(compte);
                 await _context.SaveChangesAsync();
                 TempData["Success"] = "Compte supprimé.";
             }
             return RedirectToAction(nameof(Index));
        }
    }
}
