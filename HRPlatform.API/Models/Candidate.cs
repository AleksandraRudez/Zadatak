using System.ComponentModel.DataAnnotations;

namespace HRPlatform.API.Models;

public class Candidate
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public DateTime DateOfBirth { get; set; }

    [Required]
    [MaxLength(20)]
    public string ContactNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    // Navigation
    public ICollection<CandidateSkill> CandidateSkills { get; set; } = new List<CandidateSkill>();
}