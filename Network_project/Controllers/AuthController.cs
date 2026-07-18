using Microsoft.AspNetCore.Mvc;
using SecurityProject.DTOs;
using SecurityProject.Services;
using SecurityProject.Models;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly PasswordService _passwordService;

    // قائمة مؤقتة في الميموري بدل الداتابيز
    private static List<User> _users = new List<User>();

    public AuthController(PasswordService passwordService)
    {
        _passwordService = passwordService;
    }

    // ✅ Register — بيعمل Hash للباسورد ويحفظ اليوزر
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterDto dto)
    {
        // تحقق إن اليوزر مش موجود
        if (_users.Any(u => u.Username == dto.Username))
            return BadRequest("Username already exists");

        var user = new User
        {
            Id = _users.Count + 1,
            Username = dto.Username,
            Email = dto.Email,
            // ✅ هنا جوهر التاسك — بنخزن الهاش مش الباسورد الحقيقي
            PasswordHash = _passwordService.HashPassword(dto.Password)
        };

        _users.Add(user);

        return Ok(new
        {
            Message = "User registered successfully",
            Username = user.Username,
            PasswordHash = user.PasswordHash  // عشان تشوفي الهاش في الـ response
        });
    }

    // ✅ Login — بيتحقق من الباسورد عن طريق مقارنته بالهاش
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        var user = _users.FirstOrDefault(u => u.Username == dto.Username);

        if (user == null)
            return Unauthorized("Invalid credentials");

        // ✅ جوهر الـ Verify — بيقارن الباسورد المكتوب بالهاش المخزن
        bool isValid = _passwordService.VerifyPassword(dto.Password, user.PasswordHash);

        if (!isValid)
            return Unauthorized("Invalid credentials");

        return Ok(new
        {
            Message = "Login successful",
            Username = user.Username
        });
    }
}