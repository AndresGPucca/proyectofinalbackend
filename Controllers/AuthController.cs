using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ManoVecina.API.Data;
using ManoVecina.API.DTOs;
using ManoVecina.API.Helpers;
using ManoVecina.API.Models;
using ManoVecina.API.Services;

namespace ManoVecina.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly JwtTokenService _jwt;
    public AuthController(ApplicationDbContext db, JwtTokenService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        if (await _db.Users.AnyAsync(u => u.Email == req.Email))
            return BadRequest(new { message = "Email already in use." });

        if (!Enum.TryParse<UserRole>(req.Role, true, out var role))
            role = UserRole.Client;

        var user = new User
        {
            Name = req.Name,
            Email = req.Email,
            PasswordHash = PasswordHasher.Hash(req.Password),
            Role = role
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var token = _jwt.GenerateToken(user);
        return Ok(new AuthResponse { Token = token, Role = user.Role.ToString(), UserId = user.Id, Name = user.Name });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
        if (user == null || !Helpers.PasswordHasher.Verify(req.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid credentials." });

        var token = _jwt.GenerateToken(user);
        return Ok(new AuthResponse { Token = token, Role = user.Role.ToString(), UserId = user.Id, Name = user.Name });
    }
}
