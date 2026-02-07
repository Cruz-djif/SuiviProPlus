using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SuiviProPlus.Models.Entities;

namespace SuiviProPlus.Data
{
    public static class DbInitializer
    {
        public static async Task Seed(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Utilisateur>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Ensure DB is created (optional if using migrations, but useful for quick start)
            // context.Database.Migrate();

            // Seed Roles
            string[] roles = { "Admin", "Comptable", "Employé" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Seed Admin User
            var adminEmail = "admin@suivipro.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var newAdmin = new Utilisateur
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    Nom = "Admin",
                    Prenom = "System",
                    SoldeTotal = 0,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(newAdmin, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }

            // Seed Categories
            if (!context.Categories.Any())
            {
                var categories = new List<Categorie>
                {
                    new Categorie { Nom = "Alimentation", Couleur = "#f59e0b" },
                    new Categorie { Nom = "Transport", Couleur = "#3b82f6" },
                    new Categorie { Nom = "Logement", Couleur = "#8b5cf6" },
                    new Categorie { Nom = "Santé", Couleur = "#ef4444" },
                    new Categorie { Nom = "Loisirs", Couleur = "#10b981" },
                    new Categorie { Nom = "Matériel", Couleur = "#64748b" },
                    new Categorie { Nom = "Services", Couleur = "#06b6d4" }
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }
        }
    }
}
