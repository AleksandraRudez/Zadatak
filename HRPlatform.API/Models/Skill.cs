using System.ComponentModel.DataAnnotations;

namespace HRPlatform.API.Models;

public class Skill
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    // Navigation
    public ICollection<CandidateSkill> CandidateSkills { get; set; } = new List<CandidateSkill>();
}