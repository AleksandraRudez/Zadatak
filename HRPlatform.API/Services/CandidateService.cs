using HRPlatform.API.Data;
using HRPlatform.API.DTOs;
using HRPlatform.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HRPlatform.API.Services;

public class CandidateService : ICandidateService
{
    private readonly HRDbContext _db;

    public CandidateService(HRDbContext db) => _db = db;


    private static CandidateDto ToDto(Candidate c) => new(
        c.Id,
        c.FullName,
        c.DateOfBirth,
        c.ContactNumber,
        c.Email,
        c.CandidateSkills
            .Select(cs => new SkillDto(cs.Skill.Id, cs.Skill.Name))
            .OrderBy(s => s.Name)
            .ToList()
    );

    private IQueryable<Candidate> WithSkills() =>
        _db.Candidates.Include(c => c.CandidateSkills).ThenInclude(cs => cs.Skill);


    
    public async Task<IReadOnlyList<CandidateDto>> SearchAsync(string? name, IList<int>? skillIds)
    {
        var query = WithSkills().AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(c => c.FullName.ToLower().Contains(name.ToLower()));

        if (skillIds is { Count: > 0 })
            foreach (var sid in skillIds)
                query = query.Where(c => c.CandidateSkills.Any(cs => cs.SkillId == sid));

        var candidates = await query.OrderBy(c => c.FullName).ToListAsync();
        return candidates.Select(ToDto).ToList();
    }


    public async Task<CandidateDto?> GetByIdAsync(int id)
    {
        var c = await WithSkills().FirstOrDefaultAsync(c => c.Id == id);
        return c is null ? null : ToDto(c);
    }

    public async Task<CandidateDto> CreateAsync(CreateCandidateDto dto)
    {
        bool emailTaken = await _db.Candidates.AnyAsync(
            c => c.Email.ToLower() == dto.Email.ToLower());
        if (emailTaken)
            throw new InvalidOperationException($"E-mail '{dto.Email}' is already registered.");

        var candidate = new Candidate
        {
            FullName = dto.FullName.Trim(),
            DateOfBirth = dto.DateOfBirth.Date,
            ContactNumber = dto.ContactNumber.Trim(),
            Email = dto.Email.Trim().ToLower()
        };

        if (dto.SkillIds is { Count: > 0 })
        {
            var validIds = await _db.Skills
                .Where(s => dto.SkillIds.Contains(s.Id))
                .Select(s => s.Id)
                .ToListAsync();

            foreach (var sid in validIds.Distinct())
                candidate.CandidateSkills.Add(new CandidateSkill { SkillId = sid });
        }

        _db.Candidates.Add(candidate);
        await _db.SaveChangesAsync();

        return ToDto(await WithSkills().FirstAsync(c => c.Id == candidate.Id));
    }

    public async Task<CandidateDto?> UpdateAsync(int id, UpdateCandidateDto dto)
    {
        var candidate = await WithSkills().FirstOrDefaultAsync(c => c.Id == id);
        if (candidate is null) return null;

        if (!string.IsNullOrWhiteSpace(dto.FullName))
            candidate.FullName = dto.FullName.Trim();

        if (dto.DateOfBirth.HasValue)
            candidate.DateOfBirth = dto.DateOfBirth.Value.Date;

        if (!string.IsNullOrWhiteSpace(dto.ContactNumber))
            candidate.ContactNumber = dto.ContactNumber.Trim();

        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            var normalised = dto.Email.Trim().ToLower();
            bool emailTaken = await _db.Candidates.AnyAsync(
                c => c.Email.ToLower() == normalised && c.Id != id);
            if (emailTaken)
                throw new InvalidOperationException($"E-mail '{dto.Email}' is already registered.");

            candidate.Email = normalised;
        }

        await _db.SaveChangesAsync();
        return ToDto(candidate);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var candidate = await _db.Candidates.FindAsync(id);
        if (candidate is null) return false;

        _db.Candidates.Remove(candidate);
        await _db.SaveChangesAsync();
        return true;
    }


    public async Task<CandidateDto?> AddSkillAsync(int candidateId, int skillId)
    {
        var candidate = await WithSkills().FirstOrDefaultAsync(c => c.Id == candidateId);
        if (candidate is null) return null;

        bool skillExists = await _db.Skills.AnyAsync(s => s.Id == skillId);
        if (!skillExists)
            throw new InvalidOperationException($"Skill with ID {skillId} does not exist.");

        bool alreadyHas = candidate.CandidateSkills.Any(cs => cs.SkillId == skillId);
        if (!alreadyHas)
        {
            _db.CandidateSkills.Add(new CandidateSkill { CandidateId = candidateId, SkillId = skillId });
            await _db.SaveChangesAsync();

            candidate = await WithSkills().FirstAsync(c => c.Id == candidateId);
        }

        return ToDto(candidate);
    }

    public async Task<CandidateDto?> RemoveSkillAsync(int candidateId, int skillId)
    {
        var candidate = await WithSkills().FirstOrDefaultAsync(c => c.Id == candidateId);
        if (candidate is null) return null;

        var link = candidate.CandidateSkills.FirstOrDefault(cs => cs.SkillId == skillId);
        if (link is not null)
        {
            _db.CandidateSkills.Remove(link);
            await _db.SaveChangesAsync();
            candidate = await WithSkills().FirstAsync(c => c.Id == candidateId);
        }

        return ToDto(candidate);
    }
}