namespace GestionCandidatures.Models;

public class CandidatureHistorique
{
    public int Id { get; set; }
    public int CandidatureId { get; set; }
    public Candidature? Candidature { get; set; }
    public string Statut { get; set; } = string.Empty;
    public DateTime DateChangement { get; set; } = DateTime.Now;
}
