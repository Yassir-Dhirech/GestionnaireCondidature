using GestionCandidatures.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionCandidatures.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Candidat> Candidats { get; set; }
    public DbSet<Offre> Offres { get; set; }
    public DbSet<Candidature> Candidatures { get; set; }
    public DbSet<CandidatureHistorique> CandidatureHistoriques { get; set; }
}