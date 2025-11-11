using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ManoVecina.API.Data;
using ManoVecina.API.DTOs;
using ManoVecina.API.Models;

namespace ManoVecina.API.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public ReviewsController(ApplicationDbContext db) => _db = db;

    private int GetUserId() => int.Parse(User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier)!);

    [HttpGet("worker/{workerId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetForWorker(int workerId)
        => Ok(await _db.Reviews.Where(r => r.WorkerId == workerId).OrderByDescending(r => r.Date).ToListAsync());

    [HttpPost]
    [Authorize(Policy = "ClientOnly")]
    public async Task<IActionResult> Create([FromBody] ReviewCreateDto dto)
    {
        // Can only review if a completed request exists between this client and the worker
        var clientId = GetUserId();
        bool hadCompleted = await _db.ServiceRequests.AnyAsync(r => r.ClientId == clientId && r.WorkerId == dto.WorkerId && r.Status == RequestStatus.Completed);
        if (!hadCompleted) return BadRequest(new { message = "You can only review after a completed request." });
        if (dto.Rating < 1 || dto.Rating > 5) return BadRequest(new { message = "Rating must be 1-5." });

        var rev = new Review { ClientId = clientId, WorkerId = dto.WorkerId, Rating = dto.Rating, Comment = dto.Comment, Date = DateTime.UtcNow };
        _db.Reviews.Add(rev);

        // Update worker average rating
        var reviews = await _db.Reviews.Where(r => r.WorkerId == dto.WorkerId).ToListAsync();
        double avg = reviews.Append(rev).Average(r => r.Rating);
        var profile = await _db.WorkerProfiles.FirstOrDefaultAsync(p => p.UserId == dto.WorkerId);
        if (profile != null) profile.AverageRating = avg;

        await _db.SaveChangesAsync();
        return Ok(rev);
    }
}
