using GestionCandidatures.Models;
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
                    CV = "Développeur .NET junior"
                },
                new Candidat
                {
                    Nom = "Mansouri",
                    Prenom = "Salma",
                    Email = "salma.mansouri@example.com",
                    Telephone = "0623456789",
                    CV = "Ingénieure QA et tests automatisés"
                },
                new Candidat
                {
                    Nom = "El Idrissi",
                    Prenom = "Hicham",
                    Email = "hicham.elidrissi@example.com",
                    Telephone = "0634567890",
                    CV = "Data analyst orienté BI"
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
    }
}
