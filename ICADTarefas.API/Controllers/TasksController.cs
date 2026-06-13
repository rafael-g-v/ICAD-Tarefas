using ICADTarefas.API.Data;
using ICADTarefas.API.DTOs;
using ICADTarefas.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ICADTarefas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _db;
    public TasksController(AppDbContext db) => _db = db;

    private int CurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return int.TryParse(raw, out var id) ? id : 0;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search)
    {
        var userId = CurrentUserId();
        var q = _db.Tasks.Include(t => t.ResponsibleUser)
            .Where(t => t.ResponsibleUserId == userId);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(t => t.Title.Contains(search));

        var list = await q.OrderByDescending(t => t.Id).ToListAsync();
        return Ok(list.Select(t => new TaskResponseDto
        {
            Id                  = t.Id,
            Title               = t.Title,
            Description         = t.Description,
            DueDate             = t.DueDate,
            ResponsibleUserId   = t.ResponsibleUserId,
            ResponsibleUserName = t.ResponsibleUser?.FullName ?? string.Empty,
            Difficulty          = t.Difficulty,
            IsCompleted         = t.IsCompleted
        }));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var t = await _db.Tasks.Include(x => x.ResponsibleUser).FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();
        if (t.ResponsibleUserId != CurrentUserId()) return Forbid();
        return Ok(new TaskResponseDto
        {
            Id                  = t.Id,
            Title               = t.Title,
            Description         = t.Description,
            DueDate             = t.DueDate,
            ResponsibleUserId   = t.ResponsibleUserId,
            ResponsibleUserName = t.ResponsibleUser?.FullName ?? string.Empty,
            Difficulty          = t.Difficulty,
            IsCompleted         = t.IsCompleted
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TaskCreateDto dto)
    {
        var task = new TodoTask
        {
            Title             = dto.Title,
            Description       = dto.Description,
            DueDate           = dto.DueDate,
            ResponsibleUserId = dto.ResponsibleUserId,
            Difficulty        = dto.Difficulty,
            IsCompleted       = false
        };
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, new { task.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TaskUpdateDto dto)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        if (task.ResponsibleUserId != CurrentUserId()) return Forbid();
        task.Title             = dto.Title;
        task.Description       = dto.Description;
        task.DueDate           = dto.DueDate;
        task.ResponsibleUserId = dto.ResponsibleUserId;
        task.Difficulty        = dto.Difficulty;
        task.IsCompleted       = dto.IsCompleted;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        if (task.ResponsibleUserId != CurrentUserId()) return Forbid();
        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id:int}/toggle")]
    public async Task<IActionResult> Toggle(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();
        if (task.ResponsibleUserId != CurrentUserId()) return Forbid();
        task.IsCompleted = !task.IsCompleted;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
