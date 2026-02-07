using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SuiviProPlus.Models.Entities
{
    public class Utilisateur : IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal SoldeTotal { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsValidated { get; set; } = false; // Admin validation required

        // Navigation properties
        public ICollection<Depense> Depenses { get; set; } = new List<Depense>();
        public ICollection<Revenu> Revenus { get; set; } = new List<Revenu>();
        public ICollection<Compte> Comptes { get; set; } = new List<Compte>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }

    public class Service
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal BudgetGlobal { get; set; }

        public ICollection<Utilisateur> Employes { get; set; } = new List<Utilisateur>();
        public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
    }

    public class Categorie
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Couleur { get; set; } = "#000000"; // Code Hex

        public ICollection<Depense> Depenses { get; set; } = new List<Depense>();
    }

    public enum BudgetType { ENTREPRISE, PERSONNEL }

    public class Budget
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Libelle { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantPrevu { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantConsomme { get; set; }

        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }

        public BudgetType Type { get; set; }

        public int? ServiceId { get; set; }
        public Service? Service { get; set; }

        public string? UtilisateurId { get; set; }
        public Utilisateur? Utilisateur { get; set; }

        // Methods
        public decimal Reste() => MontantPrevu - MontantConsomme;
        public double PourcentageConso() => MontantPrevu == 0 ? 0 : (double)(MontantConsomme / MontantPrevu * 100);
    }

    public enum StatutDepense { EN_ATTENTE, VALIDEE, REFUSEE }
    public enum TypeDepense { ENTREPRISE, PERSONNEL }

    public class Depense
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Montant { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;

        public string? PreuveImage { get; set; } // Path to image

        public StatutDepense Statut { get; set; } = StatutDepense.EN_ATTENTE;
        
        public TypeDepense Type { get; set; }

        public int CategorieId { get; set; }
        public Categorie? Categorie { get; set; }

        // Qui a fait la dépense
        [Required]
        public string UtilisateurId { get; set; } = string.Empty;
        public Utilisateur? Utilisateur { get; set; }

        // Si entreprise, lié à un service ou budget ?
        public int? BudgetId { get; set; }
        public Budget? Budget { get; set; }
        
        // Si personnel, lié à un compte
        public int? CompteId { get; set; }
        public Compte? Compte { get; set; }
    }

    public class Revenu
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Source { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Montant { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;

        [Required]
        public string UtilisateurId { get; set; } = string.Empty;
        public Utilisateur? Utilisateur { get; set; }
        
        public int? CompteId { get; set; }
        public Compte? Compte { get; set; }
    }

    public enum TypeCompte { CASH, BANQUE, MOBILE_MONEY }

    public class Compte
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty; // ex: "Boursorama", "Caisse"

        public TypeCompte Type { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Solde { get; set; }

        [Required]
        public string UtilisateurId { get; set; } = string.Empty;
        public Utilisateur? Utilisateur { get; set; }
    }

    public class Notification
    {
        public int Id { get; set; }

        [Required]
        public string Message { get; set; } = string.Empty;

        public DateTime Date { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;

        [Required]
        public string UtilisateurId { get; set; } = string.Empty;
        public Utilisateur? Utilisateur { get; set; }
    }

    public class Historique
    {
        public int Id { get; set; }
        public string Action { get; set; } = string.Empty; // "Ajout Dépense", "Connexion"
        public string Details { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string? UtilisateurId { get; set; } // Nullable if system action
    }
}
