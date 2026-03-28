namespace GestionCandidatures.Models;

public class Candidature
{
    public int Id { get; set; }
    public DateTime DateCandidature { get; set; } = DateTime.Now;
    public string Statut { get; set; } = "En attente";

    public int CandidatId { get; set; }
    public Candidat? Candidat { get; set; }

    public int OffreId { get; set; }
    public Offre? Offre { get; set; }

    public ICollection<CandidatureHistorique> Historiques { get; set; } = new List<CandidatureHistorique>();
}