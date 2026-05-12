using HRPlatform.API.DTOs;
using HRPlatform.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CandidatesController : ControllerBase
{
    private readonly ICandidateService _service;
    public CandidatesController(ICandidateService service) => _service = service;

    // GET api/candidates?name=ana&skillIds=1&skillIds=4
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CandidateDto>), 200)]
    public async Task<IActionResult> Search(
        [FromQuery] string? name,
        [FromQuery] List<int>? skillIds)
    {
        var result = await _service.SearchAsync(name, skillIds);
        return Ok(result);
    }

    // GET api/candidates/1
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CandidateDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var candidate = await _service.GetByIdAsync(id);
        return candidate is null ? NotFound() : Ok(candidate);
    }

    // POST api/candidates
    [HttpPost]
    [ProducesResponseType(typeof(CandidateDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Create([FromBody] CreateCandidateDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // PUT api/candidates/1
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CandidateDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCandidateDto dto)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, dto);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE api/candidates/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    // POST api/candidates/1/skills
    [HttpPost("{id:int}/skills")]
    [ProducesResponseType(typeof(CandidateDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> AddSkill(int id, [FromBody] AddSkillToCandidateDto dto)
    {
        try
        {
            var result = await _service.AddSkillAsync(id, dto.SkillId);
            return result is null ? NotFound() : Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE api/candidates/1/skills/3
    [HttpDelete("{id:int}/skills/{skillId:int}")]
    [ProducesResponseType(typeof(CandidateDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> RemoveSkill(int id, int skillId)
    {
        var result = await _service.RemoveSkillAsync(id, skillId);
        return result is null ? NotFound() : Ok(result);
    }
}