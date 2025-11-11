using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ManoVecina.API.Data;
using ManoVecina.API.DTOs;
using ManoVecina.API.Models;

namespace ManoVecina.API.Controllers;

[ApiController]
[Route("api/services")]
public class ServicesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public ServicesController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> List() => Ok(await _db.Services.ToListAsync());

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(int id)
    {
        var s = await _db.Services.FindAsync(id);
        return s == null ? NotFound() : Ok(s);
    }

    [HttpPost]
    [Authorize] // Any authenticated user can create a service listing (or restrict to Admin if preferred)
    public async Task<IActionResult> Create([FromBody] ServiceDto dto)
    {
        var s = new Service { Name = dto.Name, Description = dto.Description, Category = dto.Category };
        _db.Services.Add(s);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = s.Id }, s);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] ServiceDto dto)
    {
        var s = await _db.Services.FindAsync(id);
        if (s == null) return NotFound();
        s.Name = dto.Name; s.Description = dto.Description; s.Category = dto.Category;
        await _db.SaveChangesAsync();
        return Ok(s);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await _db.Services.FindAsync(id);
        if (s == null) return NotFound();
        _db.Services.Remove(s);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
