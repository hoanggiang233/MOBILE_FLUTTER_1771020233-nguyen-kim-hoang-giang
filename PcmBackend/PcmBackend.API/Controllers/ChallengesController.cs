using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PcmBackend.Infrastructure.Data;
using PcmBackend.Services;
using System.Security.Claims;

namespace PcmBackend.API.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class ChallengesController : ControllerBase
{
    private readonly IChallengeService _challengeService;
    private readonly ApplicationDbContext _context;

    public ChallengesController(IChallengeService challengeService, ApplicationDbContext context)
    {
        _challengeService = challengeService;
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateChallenge([FromBody] CreateChallengeDto model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var challenger = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
        if (challenger == null) return NotFound("User not found");

        // Validate opponent
        var opponent = await _context.Members.FindAsync(model.OpponentId);
        if (opponent == null) return BadRequest("Opponent not found");

        var challenge = await _challengeService.CreateChallengeAsync(
            challenger.Id,
            model.OpponentId,
            model.MatchDate,
            model.WagerAmount,
            model.Description
        );

        return Ok(new { message = "Gửi lời thách đấu thành công", challengeId = challenge.Id });
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyChallenges()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
        if (member == null) return NotFound();

        var challenges = await _challengeService.GetMyChallengesAsync(member.Id);
        
        return Ok(challenges.Select(c => new
        {
            c.Id,
            c.ChallengerId,
            challengerName = c.Challenger.FullName,
            c.OpponentId,
            opponentName = c.Opponent.FullName,
            matchDate = c.MatchDate,
            wagerAmount = c.WagerAmount,
            status = c.Status.ToString(),
            c.Description,
            c.CreatedAt,
            isMyChallenge = c.ChallengerId == member.Id
        }));
    }

    [HttpPut("{id}/accept")]
    public async Task<IActionResult> AcceptChallenge(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
        
        var result = await _challengeService.AcceptChallengeAsync(id, member!.Id);
        if (!result) return BadRequest("Không thể chấp nhận thách đấu này");

        return Ok(new { message = "Đã chấp nhận thách đấu" });
    }

    [HttpPut("{id}/reject")]
    public async Task<IActionResult> RejectChallenge(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
        
        var result = await _challengeService.RejectChallengeAsync(id, member!.Id);
        if (!result) return BadRequest("Không thể từ chối thách đấu này");

        return Ok(new { message = "Đã từ chối thách đấu" });
    }
    
    // Helper to search members
    [HttpGet("search-opponent")]
    public async Task<IActionResult> SearchOpponent([FromQuery] string query)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var currentMember = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);

        var members = await _context.Members
            .Where(m => m.Id != currentMember!.Id && (m.FullName.Contains(query) || m.User.Email.Contains(query)))
            .Take(10)
            .Select(m => new { m.Id, m.FullName, m.RankLevel, m.AvatarUrl })
            .ToListAsync();
            
        return Ok(members);
    }
}

public record CreateChallengeDto(int OpponentId, DateTime MatchDate, decimal WagerAmount, string? Description);
