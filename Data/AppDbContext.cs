using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SuiviProPlus.Models.Entities;

namespace SuiviProPlus.Data
{
    public class AppDbContext : IdentityDbContext<Utilisateur>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Service> Services { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Budget> Budgets { get; set; }
        public DbSet<Depense> Depenses { get; set; }
        public DbSet<Revenu> Revenus { get; set; }
        public DbSet<Compte> Comptes { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Historique> Historiques { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Renaming Identity Tables for cleaner MySQL structure (optional but recommended)
            builder.Entity<Utilisateur>().ToTable("utilisateur");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>().ToTable("role");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>().ToTable("user_roles");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>().ToTable("user_claims");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>().ToTable("user_logins");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>().ToTable("role_claims");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>().ToTable("user_tokens");

            // Configurations
            builder.Entity<Depense>()
                .Property(d => d.Montant)
                .HasColumnType("decimal(18,2)");
                
            builder.Entity<Budget>()
                .Property(b => b.MontantPrevu)
                .HasColumnType("decimal(18,2)");
            
            builder.Entity<Budget>()
                .Property(b => b.MontantConsomme)
                .HasColumnType("decimal(18,2)");
                
            // Relationships
            builder.Entity<Budget>()
                .HasOne(b => b.Service)
                .WithMany(s => s.Budgets)
                .HasForeignKey(b => b.ServiceId)
                .OnDelete(DeleteBehavior.SetNull); // Don't delete budget if service is deleted usually, or SetNull.

            builder.Entity<Depense>()
                .HasOne(d => d.Utilisateur)
                .WithMany(u => u.Depenses)
                .HasForeignKey(d => d.UtilisateurId)
                .OnDelete(DeleteBehavior.Cascade);

             // ... other configurations if needed
        }
    }
}
