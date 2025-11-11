using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ManoVecina.API.Data;
using ManoVecina.API.DTOs;
using ManoVecina.API.Models;

namespace ManoVecina.API.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public RequestsController(ApplicationDbContext db) => _db = db;

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetUserRole() => User.FindFirstValue(ClaimTypes.Role)!;

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> List()
    {
        var role = GetUserRole();
        var uid = GetUserId();
        var q = _db.ServiceRequests.AsQueryable();
        if (role == "Client") q = q.Where(r => r.ClientId == uid);
        if (role == "Worker") q = q.Where(r => r.WorkerId == uid);
        return Ok(await q.ToListAsync());
    }

    [HttpPost]
    [Authorize(Policy = "ClientOnly")]
    public async Task<IActionResult> Create([FromBody] ServiceRequestCreateDto dto)
    {
        // Validate that worker exists and is a worker
        var worker = await _db.Users.FindAsync(dto.WorkerId);
        if (worker == null || worker.Role != UserRole.Worker) return BadRequest(new { message = "Invalid worker." });

        var service = await _db.Services.FindAsync(dto.ServiceId);
        if (service == null) return BadRequest(new { message = "Invalid service." });

        var req = new ServiceRequest
        {
            ClientId = GetUserId(),
            WorkerId = dto.WorkerId,
            ServiceId = dto.ServiceId,
            DateRequested = dto.DateRequested ?? DateTime.UtcNow,
            Status = RequestStatus.Pending
        };
        _db.ServiceRequests.Add(req);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = req.Id }, req);
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Get(int id)
    {
        var req = await _db.ServiceRequests.FindAsync(id);
        if (req == null) return NotFound();
        var uid = GetUserId();
        var role = GetUserRole();
        if (role == "Client" && req.ClientId != uid) return Forbid();
        if (role == "Worker" && req.WorkerId != uid) return Forbid();
        return Ok(req);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] ServiceRequestUpdateStatusDto dto)
    {
        var req = await _db.ServiceRequests.FindAsync(id);
        if (req == null) return NotFound();
        var uid = GetUserId();
        var role = GetUserRole();

        if (dto.Status.Equals("Accepted", StringComparison.OrdinalIgnoreCase))
        {
            if (role != "Worker" || req.WorkerId != uid) return Forbid();
            if (req.Status != RequestStatus.Pending) return BadRequest(new { message = "Only pending requests can be accepted." });
            req.Status = RequestStatus.Accepted;
        }
        else if (dto.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase))
        {
            // either worker or client can mark completed once accepted
            if (req.Status != RequestStatus.Accepted) return BadRequest(new { message = "Only accepted requests can be completed." });
            if (!(role == "Worker" && req.WorkerId == uid) && !(role == "Client" && req.ClientId == uid)) return Forbid();
            req.Status = RequestStatus.Completed;
        }
        else if (dto.Status.Equals("Canceled", StringComparison.OrdinalIgnoreCase))
        {
            // requester (client) can cancel while pending
            if (role != "Client" || req.ClientId != uid) return Forbid();
            if (req.Status != RequestStatus.Pending) return BadRequest(new { message = "Only pending requests can be canceled." });
            req.Status = RequestStatus.Canceled;
        }
        else return BadRequest(new { message = "Invalid status." });

        await _db.SaveChangesAsync();
        return Ok(req);
    }
}
