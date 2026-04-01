using GestionCandidatures.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestionCandidatures.Data;

public static class DbInitializer
{
    public static void Seed(ApplicationDbContext context)
    {
        // Applique les migrations en attente avant d'insérer les données.
        context.Database.Migrate();

        if (!context.Candidats.Any())
        {
            context.Candidats.AddRange(
                new Candidat
                {
                    Nom = "Benali",
                    Prenom = "Yassine",
                    Email = "yassine.benali@example.com",
                    Telephone = "0612345678",
                    CV = "",
                    Competences = "ASP.NET Core, C#, SQL Server",
                    AnneesExperience = 2,
                    NiveauEtudes = "Master Informatique",
                    LinkedInUrl = "https://www.linkedin.com/",
                    PortfolioUrl = "https://github.com/"
                },
                new Candidat
                {
                    Nom = "Mansouri",
                    Prenom = "Salma",
                    Email = "salma.mansouri@example.com",
                    Telephone = "0623456789",
                    CV = "",
                    Competences = "Tests automatises, Selenium, Postman",
                    AnneesExperience = 3,
                    NiveauEtudes = "Ingenieure Logiciel",
                    LinkedInUrl = "https://www.linkedin.com/",
                    PortfolioUrl = ""
                },
                new Candidat
                {
                    Nom = "El Idrissi",
                    Prenom = "Hicham",
                    Email = "hicham.elidrissi@example.com",
                    Telephone = "0634567890",
                    CV = "",
                    Competences = "Power BI, Python, Analyse de donnees",
                    AnneesExperience = 4,
                    NiveauEtudes = "Master Data Science",
                    LinkedInUrl = "https://www.linkedin.com/",
                    PortfolioUrl = "https://github.com/"
                }
            );
        }

        if (!context.Offres.Any())
        {
            context.Offres.AddRange(
                new Offre
                {
                    Titre = "Développeur ASP.NET Core",
                    Description = "Concevoir et maintenir des applications web métier.",
                    Localisation = "Casablanca",
                    DatePublication = DateTime.Today.AddDays(-7),
                    Statut = "Ouverte"
                },
                new Offre
                {
                    Titre = "Testeur QA",
                    Description = "Mettre en place les stratégies de tests manuels et auto.",
                    Localisation = "Rabat",
                    DatePublication = DateTime.Today.AddDays(-3),
                    Statut = "Ouverte"
                },
                new Offre
                {
                    Titre = "Analyste Données",
                    Description = "Créer des tableaux de bord et analyser les KPIs.",
                    Localisation = "Marrakech",
                    DatePublication = DateTime.Today.AddDays(-1),
                    Statut = "Ouverte"
                }
            );
        }

        context.SaveChanges();

        if (!context.Candidatures.Any())
        {
            var candidats = context.Candidats.AsNoTracking().ToList();
            var offres = context.Offres.AsNoTracking().ToList();

            if (candidats.Count >= 3 && offres.Count >= 3)
            {
                context.Candidatures.AddRange(
                    new Candidature
                    {
                        CandidatId = candidats[0].Id,
                        OffreId = offres[0].Id,
                        DateCandidature = DateTime.Today.AddDays(-2),
                        Statut = "En attente"
                    },
                    new Candidature
                    {
                        CandidatId = candidats[1].Id,
                        OffreId = offres[1].Id,
                        DateCandidature = DateTime.Today.AddDays(-1),
                        Statut = "Acceptée"
                    },
                    new Candidature
                    {
                        CandidatId = candidats[2].Id,
                        OffreId = offres[2].Id,
                        DateCandidature = DateTime.Today,
                        Statut = "En attente"
                    }
                );

                context.SaveChanges();
            }
        }

        if (!context.CandidatureHistoriques.Any())
        {
            var existingCandidatures = context.Candidatures.AsNoTracking().ToList();
            if (existingCandidatures.Count > 0)
            {
                var historiques = existingCandidatures.Select(c => new CandidatureHistorique
                {
                    CandidatureId = c.Id,
                    Statut = c.Statut,
                    DateChangement = c.DateCandidature
                });

                context.CandidatureHistoriques.AddRange(historiques);
                context.SaveChanges();
            }
        }

        SeedRoleAccounts(context);
    }

    private static void SeedRoleAccounts(ApplicationDbContext context)
    {
        const string adminEmail = "admin@gestioncandidatures.ma";
        const string adminPassword = "Admin@123";
        const string candidatePassword = "Candidate@123";

        if (!context.AdminAccounts.Any())
        {
            var adminHasher = new PasswordHasher<AdminAccount>();
            var admin = new AdminAccount
            {
                Email = adminEmail
            };
            admin.PasswordHash = adminHasher.HashPassword(admin, adminPassword);
            context.AdminAccounts.Add(admin);
        }

        if (!context.CandidateAccounts.Any())
        {
            var candidat = context.Candidats.OrderBy(c => c.Id).FirstOrDefault();
            if (candidat != null)
            {
                var candidateHasher = new PasswordHasher<CandidateAccount>();
                var account = new CandidateAccount
                {
                    Email = candidat.Email.Trim().ToLowerInvariant(),
                    CandidatId = candidat.Id
                };
                account.PasswordHash = candidateHasher.HashPassword(account, candidatePassword);
                context.CandidateAccounts.Add(account);
            }
        }

        context.SaveChanges();
    }
}
