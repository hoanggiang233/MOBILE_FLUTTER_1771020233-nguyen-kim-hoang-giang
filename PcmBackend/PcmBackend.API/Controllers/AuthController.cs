using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PcmBackend.Core.Entities;
using PcmBackend.Infrastructure.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PcmBackend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IConfiguration configuration,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
            return Unauthorized(new { message = "Invalid email or password" });

        var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
        if (!result.Succeeded)
            return Unauthorized(new { message = "Invalid email or password" });

        var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == user.Id);
        if (member == null || !member.IsActive)
            return Unauthorized(new { message = "Member account is inactive" });

        // AUTO-TOPUP: If balance is low, give money for testing
        if (member.WalletBalance < 1000000)
        {
            member.WalletBalance = 10000000;
            await _context.SaveChangesAsync();
        }

        var roles = await _userManager.GetRolesAsync(user);
        var token = GenerateJwtToken(user, roles.ToList());

        return Ok(new
        {
            token,
            user = new
            {
                id = member.Id,
                userId = user.Id,
                email = user.Email,
                fullName = member.FullName,
                walletBalance = member.WalletBalance,
                tier = member.Tier.ToString(),
                rankLevel = member.RankLevel,
                avatarUrl = member.AvatarUrl,
                roles
            }
        });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto model)
    {
        var existingUser = await _userManager.FindByEmailAsync(model.Email);
        if (existingUser != null)
            return BadRequest(new { message = "Email already registered" });

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return BadRequest(new { message = string.Join(", ", errors) });
        }

        await _userManager.AddToRoleAsync(user, "Member");

        var member = new Member
        {
            UserId = user.Id,
            FullName = model.FullName,
            JoinDate = DateTime.Now,
            RankLevel = 2.0, // Default DUPR
            IsActive = true,
            WalletBalance = 5000000, // Giving 5,000,000 for testing
            Tier = Core.Enums.MemberTier.Standard,
            TotalSpent = 0
        };

        _context.Members.Add(member);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Registration successful" });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            return Unauthorized();

        var member = await _context.Members
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.UserId == userId);

        if (member == null)
            return NotFound();

        var roles = await _userManager.GetRolesAsync(member.User);

        return Ok(new
        {
            id = member.Id,
            userId = member.UserId,
            email = member.User.Email,
            fullName = member.FullName,
            joinDate = member.JoinDate,
            rankLevel = member.RankLevel,
            walletBalance = member.WalletBalance,
            tier = member.Tier.ToString(),
            totalSpent = member.TotalSpent,
            avatarUrl = member.AvatarUrl,
            roles
        });
    }

    private string GenerateJwtToken(ApplicationUser user, List<string> roles)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.Now.AddDays(Convert.ToDouble(_configuration["Jwt:ExpiresInDays"]));

        var token = new JwtSecurityToken(
            _configuration["Jwt:Issuer"],
            _configuration["Jwt:Audience"],
            claims,
            expires: expires,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public record LoginDto(string Email, string Password);
public record RegisterDto(string Email, string Password, string FullName);
