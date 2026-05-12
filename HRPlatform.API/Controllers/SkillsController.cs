using HRPlatform.API.DTOs;
using HRPlatform.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SkillsController : ControllerBase
{
    private readonly ISkillService _service;
    public SkillsController(ISkillService service) => _service = service;

    // GET api/skills
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SkillDto>), 200)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    // GET api/skills/1
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SkillDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var skill = await _service.GetByIdAsync(id);
        return skill is null ? NotFound() : Ok(skill);
    }

    // POST api/skills
    [HttpPost]
    [ProducesResponseType(typeof(SkillDto), 201)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> Create([FromBody] CreateSkillDto dto)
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

    // DELETE api/skills/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}