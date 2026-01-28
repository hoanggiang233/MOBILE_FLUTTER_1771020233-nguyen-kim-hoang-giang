using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PcmBackend.Core.Entities;
using PcmBackend.Infrastructure.Data;
using PcmBackend.Services;
using System.Security.Claims;

namespace PcmBackend.API.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class TournamentsController : ControllerBase
{
    private readonly ITournamentService _tournamentService;
    private readonly ApplicationDbContext _context;

    public TournamentsController(ITournamentService tournamentService, ApplicationDbContext context)
    {
        _tournamentService = tournamentService;
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetTournaments([FromQuery] string? status = null)
    {
        var query = _context.Tournaments.AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<Core.Enums.TournamentStatus>(status, out var statusEnum))
        {
            query = query.Where(t => t.Status == statusEnum);
        }

        var tournaments = await query
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return Ok(tournaments.Select(t => new
        {
            t.Id,
            t.Name,
            t.StartDate,
            t.EndDate,
            format = t.Format.ToString(),
            t.EntryFee,
            t.PrizePool,
            status = t.Status.ToString(),
            participantCount = t.Participants.Count
        }));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTournament(int id)
    {
        var tournament = await _context.Tournaments
            .Include(t => t.Participants)
                .ThenInclude(p => p.Member)
            .Include(t => t.Matches)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tournament == null)
            return NotFound();

        return Ok(new
        {
            tournament.Id,
            tournament.Name,
            tournament.StartDate,
            tournament.EndDate,
            format = tournament.Format.ToString(),
            tournament.EntryFee,
            tournament.PrizePool,
            status = tournament.Status.ToString(),
            participants = tournament.Participants.Select(p => new
            {
                p.Id,
                p.MemberId,
                memberName = p.Member.FullName,
                p.TeamName,
                paymentCompleted = p.PaymentCompleted
            }),
            matches = tournament.Matches.Select(m => new
            {
                m.Id,
                m.RoundName,
                m.Date,
                m.Team1_Player1Id,
                m.Team2_Player1Id,
                m.Score1,
                m.Score2,
                winningSide = m.WinningSide?.ToString(),
                status = m.Status.ToString()
            })
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateTournament([FromBody] CreateTournamentDto model)
    {
        var tournament = new Tournament
        {
            Name = model.Name,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            Format = model.Format,
            EntryFee = model.EntryFee,
            PrizePool = model.PrizePool,
            Status = Core.Enums.TournamentStatus.Registering
        };

        await _tournamentService.CreateTournamentAsync(tournament);
        return Ok(new { message = "Tạo giải đấu thành công", tournamentId = tournament.Id });
    }

    [HttpPost("{id}/join")]
    public async Task<IActionResult> JoinTournament(int id, [FromBody] JoinTournamentDto model)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == userId);
            if (member == null)
                return NotFound();

            var result = await _tournamentService.JoinTournamentAsync(id, member.Id, model.TeamName);
            if (!result)
                return BadRequest(new { message = "Không thể tham gia giải đấu này" });

            return Ok(new { message = "Tham gia giải đấu thành công" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/generate-schedule")]
    public async Task<IActionResult> GenerateSchedule(int id)
    {
        try
        {
            var matches = await _tournamentService.GenerateScheduleAsync(id);
            return Ok(new { message = "Tạo lịch thi đấu thành công", matchCount = matches.Count });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin,Referee")]
    [HttpPost("matches/{id}/result")]
    public async Task<IActionResult> UpdateMatchResult(int id, [FromBody] UpdateMatchResultDto model)
    {
        var result = await _tournamentService.UpdateMatchResultAsync(id, model.Score1, model.Score2, model.Details);
        if (!result)
            return BadRequest(new { message = "Không thể cập nhật kết quả" });

        return Ok(new { message = "Cập nhật kết quả thành công" });
    }
}

public record CreateTournamentDto(string Name, DateTime StartDate, DateTime EndDate, Core.Enums.TournamentFormat Format, decimal EntryFee, decimal PrizePool);
public record JoinTournamentDto(string? TeamName);
public record UpdateMatchResultDto(int Score1, int Score2, string? Details);
