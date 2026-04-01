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
    public DbSet<CandidateAccount> CandidateAccounts { get; set; }
    public DbSet<AdminAccount> AdminAccounts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CandidateAccount>()
            .HasIndex(a => a.Email)
            .IsUnique();

        modelBuilder.Entity<CandidateAccount>()
            .HasIndex(a => a.CandidatId)
            .IsUnique();

        modelBuilder.Entity<AdminAccount>()
            .HasIndex(a => a.Email)
            .IsUnique();
    }
}