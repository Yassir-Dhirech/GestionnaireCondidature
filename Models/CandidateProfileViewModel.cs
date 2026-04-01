using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GestionCandidatures.Models;

public class CandidateProfileViewModel
{
    public int Id { get; set; }

    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Prenom")]
    public string Prenom { get; set; } = string.Empty;

    [Display(Name = "Email")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Telephone")]
    public string Telephone { get; set; } = string.Empty;

    [Display(Name = "Annees d'experience")]
    public int? AnneesExperience { get; set; }

    [Display(Name = "Niveau d'etudes")]
    public string NiveauEtudes { get; set; } = string.Empty;

    [Display(Name = "Competences")]
    public string Competences { get; set; } = string.Empty;

    [Display(Name = "Lien LinkedIn")]
    public string LinkedInUrl { get; set; } = string.Empty;

    [Display(Name = "Portfolio / GitHub")]
    public string PortfolioUrl { get; set; } = string.Empty;

    public string? CurrentCvPath { get; set; }

    [Display(Name = "CV (PDF)")]
    public IFormFile? CvFile { get; set; }
}