using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public AuthController(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }
        [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        try
        {
            var user = _context.Employees.FirstOrDefault(u => u.Username == request.Username);
            if (user == null) return Unauthorized("Неверный логин или пароль");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash)) 
                return Unauthorized("Неверный логин или пароль");

            // Генерируем JWT токен
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            
            return Ok(new { token = tokenHandler.WriteToken(token) });
        }
        catch (Exception ex)
        {
            // Временно возвращаем ошибку прямо в Swagger
            return StatusCode(500, $"Настоящая ошибка: {ex.Message}. Внутренняя: {ex.InnerException?.Message}");
        }
    }
    // [HttpPost("login")]
    // public IActionResult Login(LoginRequest request)
    // {
    //     var user = _context.Employees.FirstOrDefault(u => u.Username == request.Username);
    //     if (user == null) return Unauthorized("Неверный логин или пароль");

    //     if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash)) 
    //         return Unauthorized("Неверный логин или пароль");

    //     // Генерируем JWT токен
    //     var tokenHandler = new JwtSecurityTokenHandler();
    //     var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);
    //     var tokenDescriptor = new SecurityTokenDescriptor
    //     {
    //         Subject = new ClaimsIdentity(new[]
    //         {
    //             new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
    //             new Claim(ClaimTypes.Name, user.Username),
    //             new Claim(ClaimTypes.Role, user.Role)
    //         }),
    //         Expires = DateTime.UtcNow.AddHours(2),
    //         SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
    //     };
    //     var token = tokenHandler.CreateToken(tokenDescriptor);
        
       
    //     return Ok(new { token = tokenHandler.WriteToken(token) });
    // }
}