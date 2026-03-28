namespace GestionCandidatures.Models;

public class Candidat
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string CV { get; set; } = string.Empty;
    public string Competences { get; set; } = string.Empty;
    public int? AnneesExperience { get; set; }
    public string NiveauEtudes { get; set; } = string.Empty;
    public string LinkedInUrl { get; set; } = string.Empty;
    public string PortfolioUrl { get; set; } = string.Empty;

    public ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
}