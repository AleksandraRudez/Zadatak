using HRPlatform.API.DTOs;

namespace HRPlatform.API.Services;

public interface ICandidateService
{
    Task<IReadOnlyList<CandidateDto>> SearchAsync(string? name, IList<int>? skillIds);
    Task<CandidateDto?> GetByIdAsync(int id);
    Task<CandidateDto> CreateAsync(CreateCandidateDto dto);
    Task<CandidateDto?> UpdateAsync(int id, UpdateCandidateDto dto);
    Task<bool> DeleteAsync(int id);

    Task<CandidateDto?> AddSkillAsync(int candidateId, int skillId);
    Task<CandidateDto?> RemoveSkillAsync(int candidateId, int skillId);
}