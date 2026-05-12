using HRPlatform.API.Data;
using HRPlatform.API.DTOs;
using HRPlatform.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HRPlatform.API.Services;

public class SkillService : ISkillService
{
    private readonly HRDbContext _db;

    public SkillService(HRDbContext db) => _db = db;

    public async Task<IReadOnlyList<SkillDto>> GetAllAsync() =>
        await _db.Skills
            .OrderBy(s => s.Name)
            .Select(s => new SkillDto(s.Id, s.Name))
            .ToListAsync();

    public async Task<SkillDto?> GetByIdAsync(int id)
    {
        var skill = await _db.Skills.FindAsync(id);
        return skill is null ? null : new SkillDto(skill.Id, skill.Name);
    }

    public async Task<SkillDto> CreateAsync(CreateSkillDto dto)
    {
        bool exists = await _db.Skills.AnyAsync(
            s => s.Name.ToLower() == dto.Name.ToLower());

        if (exists)
            throw new InvalidOperationException($"Skill '{dto.Name}' already exists.");

        var skill = new Skill { Name = dto.Name.Trim() };
        _db.Skills.Add(skill);
        await _db.SaveChangesAsync();
        return new SkillDto(skill.Id, skill.Name);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var skill = await _db.Skills.FindAsync(id);
        if (skill is null) return false;

        _db.Skills.Remove(skill);
        await _db.SaveChangesAsync();
        return true;
    }
}