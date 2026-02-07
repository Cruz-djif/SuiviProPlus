CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `Categories` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Couleur` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_Categories` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Historiques` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Action` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Details` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Date` datetime(6) NOT NULL,
    `UtilisateurId` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_Historiques` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `role` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_role` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Services` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Description` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
    `BudgetGlobal` decimal(18,2) NOT NULL,
    CONSTRAINT `PK_Services` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `role_claims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `RoleId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
    `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_role_claims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_role_claims_role_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `role` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `utilisateur` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Nom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Prenom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `SoldeTotal` decimal(18,2) NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `ServiceId` int NULL,
    `UserName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedUserName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `Email` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedEmail` varchar(256) CHARACTER SET utf8mb4 NULL,
    `EmailConfirmed` tinyint(1) NOT NULL,
    `PasswordHash` longtext CHARACTER SET utf8mb4 NULL,
    `SecurityStamp` longtext CHARACTER SET utf8mb4 NULL,
    `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
    `PhoneNumber` longtext CHARACTER SET utf8mb4 NULL,
    `PhoneNumberConfirmed` tinyint(1) NOT NULL,
    `TwoFactorEnabled` tinyint(1) NOT NULL,
    `LockoutEnd` datetime(6) NULL,
    `LockoutEnabled` tinyint(1) NOT NULL,
    `AccessFailedCount` int NOT NULL,
    CONSTRAINT `PK_utilisateur` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_utilisateur_Services_ServiceId` FOREIGN KEY (`ServiceId`) REFERENCES `Services` (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Budgets` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Libelle` varchar(200) CHARACTER SET utf8mb4 NOT NULL,
    `MontantPrevu` decimal(18,2) NOT NULL,
    `MontantConsomme` decimal(18,2) NOT NULL,
    `DateDebut` datetime(6) NOT NULL,
    `DateFin` datetime(6) NOT NULL,
    `Type` int NOT NULL,
    `ServiceId` int NULL,
    `UtilisateurId` varchar(255) CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_Budgets` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Budgets_Services_ServiceId` FOREIGN KEY (`ServiceId`) REFERENCES `Services` (`Id`) ON DELETE SET NULL,
    CONSTRAINT `FK_Budgets_utilisateur_UtilisateurId` FOREIGN KEY (`UtilisateurId`) REFERENCES `utilisateur` (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Comptes` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nom` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Type` int NOT NULL,
    `Solde` decimal(18,2) NOT NULL,
    `UtilisateurId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_Comptes` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Comptes_utilisateur_UtilisateurId` FOREIGN KEY (`UtilisateurId`) REFERENCES `utilisateur` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `Notifications` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Message` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Date` datetime(6) NOT NULL,
    `IsRead` tinyint(1) NOT NULL,
    `UtilisateurId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_Notifications` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Notifications_utilisateur_UtilisateurId` FOREIGN KEY (`UtilisateurId`) REFERENCES `utilisateur` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `user_claims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
    `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_user_claims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_user_claims_utilisateur_UserId` FOREIGN KEY (`UserId`) REFERENCES `utilisateur` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `user_logins` (
    `LoginProvider` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderKey` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderDisplayName` longtext CHARACTER SET utf8mb4 NULL,
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_user_logins` PRIMARY KEY (`LoginProvider`, `ProviderKey`),
    CONSTRAINT `FK_user_logins_utilisateur_UserId` FOREIGN KEY (`UserId`) REFERENCES `utilisateur` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `user_roles` (
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `RoleId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_user_roles` PRIMARY KEY (`UserId`, `RoleId`),
    CONSTRAINT `FK_user_roles_role_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `role` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_user_roles_utilisateur_UserId` FOREIGN KEY (`UserId`) REFERENCES `utilisateur` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `user_tokens` (
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `LoginProvider` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Value` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_user_tokens` PRIMARY KEY (`UserId`, `LoginProvider`, `Name`),
    CONSTRAINT `FK_user_tokens_utilisateur_UserId` FOREIGN KEY (`UserId`) REFERENCES `utilisateur` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `Depenses` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Description` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Montant` decimal(18,2) NOT NULL,
    `Date` datetime(6) NOT NULL,
    `PreuveImage` longtext CHARACTER SET utf8mb4 NULL,
    `Statut` int NOT NULL,
    `Type` int NOT NULL,
    `CategorieId` int NOT NULL,
    `UtilisateurId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `BudgetId` int NULL,
    CONSTRAINT `PK_Depenses` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Depenses_Budgets_BudgetId` FOREIGN KEY (`BudgetId`) REFERENCES `Budgets` (`Id`),
    CONSTRAINT `FK_Depenses_Categories_CategorieId` FOREIGN KEY (`CategorieId`) REFERENCES `Categories` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_Depenses_utilisateur_UtilisateurId` FOREIGN KEY (`UtilisateurId`) REFERENCES `utilisateur` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `Revenus` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Source` varchar(200) CHARACTER SET utf8mb4 NOT NULL,
    `Montant` decimal(18,2) NOT NULL,
    `Date` datetime(6) NOT NULL,
    `UtilisateurId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `CompteId` int NULL,
    CONSTRAINT `PK_Revenus` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Revenus_Comptes_CompteId` FOREIGN KEY (`CompteId`) REFERENCES `Comptes` (`Id`),
    CONSTRAINT `FK_Revenus_utilisateur_UtilisateurId` FOREIGN KEY (`UtilisateurId`) REFERENCES `utilisateur` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_Budgets_ServiceId` ON `Budgets` (`ServiceId`);

CREATE INDEX `IX_Budgets_UtilisateurId` ON `Budgets` (`UtilisateurId`);

CREATE INDEX `IX_Comptes_UtilisateurId` ON `Comptes` (`UtilisateurId`);

CREATE INDEX `IX_Depenses_BudgetId` ON `Depenses` (`BudgetId`);

CREATE INDEX `IX_Depenses_CategorieId` ON `Depenses` (`CategorieId`);

CREATE INDEX `IX_Depenses_UtilisateurId` ON `Depenses` (`UtilisateurId`);

CREATE INDEX `IX_Notifications_UtilisateurId` ON `Notifications` (`UtilisateurId`);

CREATE INDEX `IX_Revenus_CompteId` ON `Revenus` (`CompteId`);

CREATE INDEX `IX_Revenus_UtilisateurId` ON `Revenus` (`UtilisateurId`);

CREATE UNIQUE INDEX `RoleNameIndex` ON `role` (`NormalizedName`);

CREATE INDEX `IX_role_claims_RoleId` ON `role_claims` (`RoleId`);

CREATE INDEX `IX_user_claims_UserId` ON `user_claims` (`UserId`);

CREATE INDEX `IX_user_logins_UserId` ON `user_logins` (`UserId`);

CREATE INDEX `IX_user_roles_RoleId` ON `user_roles` (`RoleId`);

CREATE INDEX `EmailIndex` ON `utilisateur` (`NormalizedEmail`);

CREATE INDEX `IX_utilisateur_ServiceId` ON `utilisateur` (`ServiceId`);

CREATE UNIQUE INDEX `UserNameIndex` ON `utilisateur` (`NormalizedUserName`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260207003027_InitialCreate', '7.0.14');

COMMIT;

