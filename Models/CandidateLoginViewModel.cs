using System.ComponentModel.DataAnnotations;

namespace GestionCandidatures.Models;

public class CandidateLoginViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}