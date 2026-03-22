namespace GestionCandidatures.Models;

public class Offre
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Localisation { get; set; } = string.Empty;
    public DateTime DatePublication { get; set; } = DateTime.Now;
    public string Statut { get; set; } = "Ouverte";

    public ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
}