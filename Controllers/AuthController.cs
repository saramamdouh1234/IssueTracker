using Microsoft.AspNetCore.Mvc;
using IssueTrackerApi.DTOs;
using IssueTrackerApi.Services;
using IssueTrackerApi.Data;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using IssueTrackerApi.Models;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly JwtService _jwtService;
    private readonly ApiDbContext _db;

    public AuthController(JwtService jwtService, ApiDbContext db)
    {
        _jwtService = jwtService;
        _db = db;
    }
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserLogin request)
    {
        var passwordHasher = new PasswordHasher<User>();
        var user = new User { Username = request.Username };

        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok("User registered successfully");
    }


    [HttpPost("login")]
    public IActionResult Login([FromBody] UserLogin userLogin)
    {
        var user = _db.Users.FirstOrDefault(u => u.Username == userLogin.Username);

        if (user != null)
        {
            var passwordHasher = new PasswordHasher<User>();
            var verificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, userLogin.Password);
            if (verificationResult == PasswordVerificationResult.Success)
            {
                var token = _jwtService.GenerateToken(user.Username);
                return Ok(new { token });
            }
        }

        return Unauthorized("Invalid credentials");

    }
}
