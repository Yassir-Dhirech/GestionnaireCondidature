# Gestion Candidatures

Application web ASP.NET Core MVC pour gérer un processus de recrutement simple.

## Description

Le projet permet de gérer:

- les candidats
- les offres d'emploi
- les candidatures liées aux candidats et aux offres

L'application utilise Entity Framework Core avec SQLite.

## Fonctionnalités principales

- CRUD complet pour `Candidat`
- CRUD complet pour `Offre`
- CRUD complet pour `Candidature`
- Tableau de bord d'accueil avec indicateurs
- Données de démarrage insérées automatiquement si la base est vide

## Stack technique

- .NET 9
- ASP.NET Core MVC
- Entity Framework Core
- SQLite
- Bootstrap + CSS personnalisé

## Prérequis

- SDK .NET 9 installé
- Git

Vérifier votre version .NET:

```bash
dotnet --version
```

## Installation locale

1. Cloner le dépôt:

```bash
git clone https://github.com/moslimar/Gestion-Candidatures.git
```

2. Aller dans le dossier du projet:

```bash
cd Gestion-Candidatures/GestionCandidatures
```

3. Restaurer les dépendances:

```bash
dotnet restore
```

4. Compiler le projet:

```bash
dotnet build
```

## Lancer le projet

Démarrage standard:

```bash
dotnet run
```

Démarrage en mode watch (rechargement auto):

```bash
dotnet watch
```

## Base de données

- Base SQLite locale: `candidatures.db`
- Au démarrage, l'application applique les migrations et initialise la base.
- Si les tables sont vides, des données de test sont ajoutées automatiquement.

## Données de démarrage

Le seeding automatique ajoute:

- 3 candidats
- 3 offres
- 3 candidatures

Fichier concerné:

- `Data/DbInitializer.cs`

## Structure du projet

```text
Controllers/      # Contrôleurs MVC
Models/           # Entités métier
Data/             # DbContext et initialisation de données
Views/            # Vues Razor
wwwroot/          # Assets statiques (CSS/JS/libs)
Migrations/       # Migrations Entity Framework Core
Program.cs        # Point d'entrée de l'application
```

## Commandes utiles

```bash
# Nettoyer
 dotnet clean

# Recompiler
 dotnet build

# Exécuter
 dotnet run
```

## Auteur

Projet réalisé par moslimar.
