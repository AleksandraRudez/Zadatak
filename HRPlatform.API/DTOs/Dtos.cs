using System.ComponentModel.DataAnnotations;

namespace HRPlatform.API.DTOs;

// ── Skill DTOs
public record SkillDto(int Id, string Name);

public record CreateSkillDto(
    [Required][MaxLength(100)] string Name
);

// ── Candidate DTOs
public record CandidateDto(
    int Id,
    string FullName,
    DateTime DateOfBirth,
    string ContactNumber,
    string Email,
    IReadOnlyList<SkillDto> Skills
);

public record CreateCandidateDto(
    [Required][MaxLength(200)] string FullName,
    [Required] DateTime DateOfBirth,
    [Required][MaxLength(20)] string ContactNumber,
    [Required][EmailAddress][MaxLength(255)] string Email,
    List<int>? SkillIds = null
);

public record UpdateCandidateDto(
    [MaxLength(200)] string? FullName,
    DateTime? DateOfBirth,
    [MaxLength(20)] string? ContactNumber,
    [EmailAddress][MaxLength(255)] string? Email
);

public record AddSkillToCandidateDto(
    [Required] int SkillId
);