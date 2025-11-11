using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ManoVecina.API.Data;
using ManoVecina.API.DTOs;
using ManoVecina.API.Models;
using ManoVecina.API.Services;

namespace ManoVecina.API.Controllers;

[ApiController]
[Route("api/workers")]
public class WorkerProfilesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly WhatsAppLinkBuilder _wa;

    public WorkerProfilesController(ApplicationDbContext db, WhatsAppLinkBuilder wa)
    {
        _db = db;
        _wa = wa;
    }

    // Helpers seguros: devuelven 401 si falta el claim
    private bool TryGetUserId(out int userId)
    {
        userId = 0;
        var val = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(val, out userId);
    }

    private string GetUserRole() =>
        User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    // -------- Public / Listado --------

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> List()
    {
        var data = await _db.WorkerProfiles
            .Select(w => new
            {
                w.Id,
                w.UserId,
                w.Trade,
                w.Zone,
                w.Bio,
                w.Availability,
                w.AverageRating,
                w.PhotoUrl,
                w.GalleryUrls,
                w.PhoneNumber
            })
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(int id)
    {
        var w = await _db.WorkerProfiles.FindAsync(id);
        return w == null ? NotFound() : Ok(w);
    }

    // -------- Create (solo Worker autenticado) --------

    [HttpPost]
    [Authorize(Policy = "WorkerOnly")]
    public async Task<IActionResult> Create([FromBody] WorkerProfileCreateDto dto)
    {
        if (!TryGetUserId(out var uid))
            return Unauthorized(new { message = "Invalid token claims. Please login again as Worker." });

        // un worker solo puede tener 1 perfil
        if (await _db.WorkerProfiles.AnyAsync(x => x.UserId == uid))
            return BadRequest(new { message = "Worker already has a profile." });

        var profile = new WorkerProfile
        {
            UserId = uid,
            Trade = dto.Trade,
            Zone = dto.Zone,
            Bio = dto.Bio,
            Availability = dto.Availability,
            PhotoUrl = dto.PhotoUrl,
            GalleryUrls = dto.GalleryUrls,
            PhoneNumber = dto.PhoneNumber
        };

        _db.WorkerProfiles.Add(profile);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = profile.Id }, profile);
    }

    // -------- Update (solo dueño del perfil) --------

    [HttpPut("{id:int}")]
    [Authorize(Policy = "WorkerOnly")]
    public async Task<IActionResult> Update(int id, [FromBody] WorkerProfileUpdateDto dto)
    {
        if (!TryGetUserId(out var uid))
            return Unauthorized(new { message = "Invalid token claims. Please login again as Worker." });

        var profile = await _db.WorkerProfiles.FindAsync(id);
        if (profile == null) return NotFound(new { message = "Profile not found." });
        if (profile.UserId != uid) return Forbid();

        profile.Trade = dto.Trade;
        profile.Zone = dto.Zone;
        profile.Bio = dto.Bio;
        profile.Availability = dto.Availability;
        profile.PhotoUrl = dto.PhotoUrl;
        profile.GalleryUrls = dto.GalleryUrls;
        profile.PhoneNumber = dto.PhoneNumber;

        await _db.SaveChangesAsync();
        return Ok(profile);
    }

    // -------- Delete (solo dueño del perfil) --------

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "WorkerOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!TryGetUserId(out var uid))
            return Unauthorized(new { message = "Invalid token claims. Please login again as Worker." });

        var profile = await _db.WorkerProfiles.FindAsync(id);
        if (profile == null) return NotFound(new { message = "Profile not found." });
        if (profile.UserId != uid) return Forbid();

        _db.WorkerProfiles.Remove(profile);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // -------- WhatsApp link (público) --------

    [HttpGet("{id:int}/whatsapp-link")]
    [AllowAnonymous]
    public async Task<IActionResult> WhatsAppLink(int id, [FromQuery] string message = "Hi! I found you on ManoVecina.")
    {
        var profile = await _db.WorkerProfiles.FindAsync(id);
        if (profile == null) return NotFound(new { message = "Profile not found." });
        if (string.IsNullOrWhiteSpace(profile.PhoneNumber))
            return BadRequest(new { message = "This worker has no phone number set." });

        var link = _wa.BuildLink(profile.PhoneNumber!, message);
        return Ok(new { link });
    }
}
