using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using SmartAIChatBot.Data;
using SmartAIChatBot.Interfaces;
using SmartAIChatBot.Models;
using Microsoft.Extensions.Logging;

namespace SmartAIChatBot.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IJwtService _jwt;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AppDbContext db, IJwtService jwt, ILogger<AuthController> logger)
        {
            _db = db;
            _jwt = jwt;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegister dto)
        {
            _logger.LogInformation("Register attempt for user {UserName}", dto.UserName);

            if (_db.Users.Any(u => u.Username == dto.UserName))
            {
                _logger.LogWarning("Register failed: User {UserName} already exists", dto.UserName);
                return BadRequest("User already exists");
            }

            try
            {
                using var hmac = new HMACSHA256();

                var user = new Users
                {
                    Username = dto.UserName,
                    PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password)),
                    PasswordSalt = hmac.Key,
                    Role = dto.Role
                };

                _db.Users.Add(user);
                await _db.SaveChangesAsync();

                _logger.LogInformation("User {UserName} registered successfully with role {Role}", dto.UserName, dto.Role);
                return Ok("User registered");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while registering user {UserName}", dto.UserName);
                return StatusCode(500, "An error occurred during registration");
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLogin dto)
        {
            _logger.LogInformation("Login attempt for user {UserName}", dto.UserName);

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == dto.UserName);
            if (user == null)
            {
                _logger.LogWarning("Login failed: User {UserName} not found", dto.UserName);
                return Unauthorized("Invalid username");
            }

            using var hmac = new HMACSHA256(user.PasswordSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password));
            if (!computedHash.SequenceEqual(user.PasswordHash))
            {
                _logger.LogWarning("Login failed: Invalid password for user {UserName}", dto.UserName);
                return Unauthorized("Invalid password");
            }

            var token = _jwt.GenerateToken(user);

            _logger.LogInformation("User {UserName} logged in successfully", dto.UserName);
            return Ok(new { token });
        }
    }
}
