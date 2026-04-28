using Application.Applications.Admins;
using Application.Services;
using Infrastructure;
using Microsoft.EntityFrameworkCore; // ← yeh hona chahiye
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static System.Net.WebRequestMethods;
using Domain;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AdminController : ControllerBase
{
    private readonly IAdminApplication _adminAppplication;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;
    private readonly DataContext _context;
    public AdminController(IAdminApplication adminApplication,IConfiguration configuration,DataContext context,IEmailService emailService)
    {
        _adminAppplication = adminApplication;
        _emailService = emailService;
        _configuration = configuration;
        _context = context;
    }
    [HttpPost("forgot")]
    public async Task<IActionResult> ForgotPassword(string email)
    {
        //var exists = await _context.Admins.FirstOrDefaultAsync(x => x.Email == email);
        var exists = await _context.Admins
    .Where(x => x.Email == email)
    .FirstOrDefaultAsync();
        if (exists == null)
        {
            return BadRequest("User not exists");
        }

        int otpCode = OtpGenerate();

        var otp = new Otp
        {
            AdminId = exists.Id,
            Code = otpCode,
            CreateDate = DateTime.UtcNow,
        };

        await _context.Otps.AddAsync(otp);
        await _context.SaveChangesAsync();

        string subject = "Password Reset";
        string body = $"Your Otp code is {otpCode}.";

        await _emailService.SendEmail(email, subject, body);

        return Ok("Reset email sent");
    }


    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp(int code)
    {
        var otp = await _context.Otps.FirstOrDefaultAsync(x => x.Code == code);

        if (otp == null)
        {
            return BadRequest("Otp code not found");
        }

        var user = await _context.Admins.FirstOrDefaultAsync(x => x.Id == otp.AdminId);

        if (user == null)
        {
            return BadRequest("User not found");
        }

        string token = GenerateToken(user.Email);

        return Ok(token);
    }
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPass(string newPassword)
    {
        var email = User.FindFirst("username")?.Value;

        if (string.IsNullOrEmpty(email))
            return BadRequest("User claim not found.");

        var user = await _context.Admins.FirstOrDefaultAsync(x => x.Email == email);


        if (user == null)
        {
            return BadRequest("User not found");
        }

        user.Password = newPassword;

        _context.Admins.Update(user);
        await _context.SaveChangesAsync();

        return Ok("Password changed");
    }
    [Authorize]
    [HttpGet("change-password")]
    public async Task<IActionResult> ResetPass1(string newPassword)
    {
        var email = User.FindFirst("username");

        var user = await _context.Admins.FirstOrDefaultAsync(x => x.Email == email.Value);
 
        if (user == null)
        {
            return BadRequest("User not found");
        }

        user.Password = newPassword;

        _context.Admins.Update(user);
        await _context.SaveChangesAsync();

        return Ok("Password changed");
    } 
    [HttpGet]
    public IActionResult Get()
    {
        var username = User.Identity.Name;

        return Ok(new
        {
            Message = "Success",
            Username = username
        });
    }
    [HttpPost("login")]
    public IActionResult Login(string username, string password)
    {
        var user = _context.Admins.FirstOrDefault(x=>x.Email==username && x.Password==password);
        if (user!=null)
        {
            var token = GenerateToken(username);
            return Ok(new { Token = token, Message = "Success" });
        }

        return BadRequest("Username or password is incorrect");
    }
    private string GenerateToken(string username)
    {
        var authKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWTSettings:SecretKey"]));
        var claims = new List<Claim>
    {
               new Claim("username", username) 
    };
        var token = new JwtSecurityToken(
            issuer: _configuration["JWTSettings:Issuer"],
            audience: _configuration["JWTSettings:Audience"],
            claims:claims, 
            expires: DateTime.Now.AddDays(1),
                        signingCredentials: new SigningCredentials(authKey, SecurityAlgorithms.HmacSha256)
            );

        var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

        return jwtToken;
    }
    private int OtpGenerate()
    {
        var random = new Random();
        return random.Next(1000, 9999);
    }
}



