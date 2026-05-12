using HRPlatform.API.DTOs;

namespace HRPlatform.API.Services;

public interface ISkillService
{
    Task<IReadOnlyList<SkillDto>> GetAllAsync();
    Task<SkillDto?> GetByIdAsync(int id);
    Task<SkillDto> CreateAsync(CreateSkillDto dto);
    Task<bool> DeleteAsync(int id);
}