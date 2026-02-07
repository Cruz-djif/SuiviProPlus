# Suivi Pro +

Une application professionnelle de gestion financière et budgétaire développée en **ASP.NET Core MVC (C#)** avec **Clean Architecture**.

## 🚀 Fonctionnalités Clés
- **Tableau de Bord** : Vue d'ensemble avec graphiques dynamiques (Chart.js) et statistiques en temps réel.
- **Gestion des Dépenses** : 
    - Dépenses Personnelles (Validation automatique).
    - Dépenses Entreprise (Workflow de validation Admin/Comptable).
- **Budgétisation** : Allocation de budgets par Service.
- **Services Entreprise** : Gestion des départements et budgets globaux.
- **Comptes Personnels** : Suivi des soldes Cash, Banque, Mobile Money.
- **Sécurité** : Authentification complète, Reroulement par rôles (Admin, Comptable, Employé).

## 🛠 Prérequis
- **.NET 7.0 SDK** (ou supérieur)
- **MySQL** (Serveur local ou docker)

## ⚙️ Installation & Configuration

### 1. Base de Données
Le projet est configuré pour se connecter à une base de données MySQL locale.
Modifiez la chaîne de connexion si nécessaire dans `appsettings.json` :
```json
"DefaultConnection": "Server=localhost;Database=SuiviProPlus;User=root;Password=;"
```

#### Option A: Création automatique (Code-First)
L'application tentera de créer la base et les tables au démarrage via les Migrations EF Core si la base est accessible.
Assurez-vous que votre serveur MySQL est lancé.

#### Option B: Script SQL
Un script SQL complet est disponible à la racine : `mysql_init.sql`.
Vous pouvez l'exécuter dans votre client MySQL (Workbench, phpMyAdmin) pour créer la structure.

### 2. Lancement
Ouvrez un terminal dans le dossier `SuiviProPlus` :

```bash
# Restaurer les dépendances
dotnet restore

# Lancer l'application
dotnet run
```

Accédez à : `https://localhost:7044` (le port peut varier, vérifiez la sortie terminal).

### 3. Connexion
Un utilisateur administrateur est créé automatiquement au premier lancement :
- **Email** : `admin@suivipro.com`
- **Mot de passe** : `Admin123!`

## 📁 Structure du Projet
- ` Controllers/` : Logique métier et points d'entrée HTTP.
- ` Models/`
    - `Entities/` : Classes représentant la structure BDD (Utilisateur, Depense, Budget...).
    - `ViewModels/` : Modèles pour l'affichage (Dashboard, Login).
- ` Data/` : DbContext et Migrations.
- ` Views/` : Interface utilisateur (Razor + Tailwind CSS).
- ` wwwroot/` : Ressources statiques (Images, JS).

## 🎨 Design
L'interface utilise **Tailwind CSS** (via CDN) pour un rendu moderne, responsive et épuré.
Le **Mode Sombre** est partiellement supporté par la structure CSS.
