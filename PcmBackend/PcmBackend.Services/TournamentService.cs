using Microsoft.EntityFrameworkCore;
using PcmBackend.Core.Entities;
using PcmBackend.Core.Enums;
using PcmBackend.Infrastructure.Data;

namespace PcmBackend.Services;

public interface ITournamentService
{
    Task<Tournament> CreateTournamentAsync(Tournament tournament);
    Task<bool> JoinTournamentAsync(int tournamentId, int memberId, string? teamName = null);
    Task<List<Match>> GenerateScheduleAsync(int tournamentId);
    Task<bool> UpdateMatchResultAsync(int matchId, int score1, int score2, string? details = null);
}

public class TournamentService : ITournamentService
{
    private readonly ApplicationDbContext _context;
    private readonly IWalletService _walletService;

    public TournamentService(ApplicationDbContext context, IWalletService walletService)
    {
        _context = context;
        _walletService = walletService;
    }

    public async Task<Tournament> CreateTournamentAsync(Tournament tournament)
    {
        tournament.CreatedAt = DateTime.Now;
        _context.Tournaments.Add(tournament);
        await _context.SaveChangesAsync();
        return tournament;
    }

    public async Task<bool> JoinTournamentAsync(int tournamentId, int memberId, string? teamName = null)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var tournament = await _context.Tournaments.FindAsync(tournamentId);
            if (tournament == null || tournament.Status != TournamentStatus.Registering)
                return false;

            // Check if already joined
            var existing = await _context.TournamentParticipants
                .AnyAsync(p => p.TournamentId == tournamentId && p.MemberId == memberId);
            if (existing)
                return false;

            // Charge entry fee
            var walletTransaction = await _walletService.ChargeWalletAsync(
                memberId,
                tournament.EntryFee,
                TransactionType.Payment,
                $"Phí tham gia {tournament.Name}",
                tournamentId.ToString()
            );

            var participant = new TournamentParticipant
            {
                TournamentId = tournamentId,
                MemberId = memberId,
                TeamName = teamName,
                PaymentCompleted = true,
                TransactionId = walletTransaction.Id,
                JoinedAt = DateTime.Now
            };

            _context.TournamentParticipants.Add(participant);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<Match>> GenerateScheduleAsync(int tournamentId)
    {
        var tournament = await _context.Tournaments
            .Include(t => t.Participants)
            .ThenInclude(p => p.Member)
            .FirstOrDefaultAsync(t => t.Id == tournamentId);

        if (tournament == null)
            throw new Exception("Tournament not found");

        var participants = tournament.Participants.ToList();
        if (participants.Count < 2)
            throw new Exception("Not enough participants");

        var matches = new List<Match>();

        if (tournament.Format == TournamentFormat.Knockout)
        {
            // Simple knockout: pair participants
            for (int i = 0; i < participants.Count - 1; i += 2)
            {
                var match = new Match
                {
                    TournamentId = tournamentId,
                    RoundName = "Round 1",
                    Date = tournament.StartDate,
                    Team1_Player1Id = participants[i].MemberId,
                    Team2_Player1Id = participants[i + 1].MemberId,
                    Status = MatchStatus.Scheduled,
                    IsRanked = true
                };
                matches.Add(match);
            }
        }
        else if (tournament.Format == TournamentFormat.RoundRobin)
        {
            // Round robin: everyone plays everyone
            for (int i = 0; i < participants.Count; i++)
            {
                for (int j = i + 1; j < participants.Count; j++)
                {
                    var match = new Match
                    {
                        TournamentId = tournamentId,
                        RoundName = "Group Stage",
                        Date = tournament.StartDate.AddDays(matches.Count / 4), // Spread over days
                        Team1_Player1Id = participants[i].MemberId,
                        Team2_Player1Id = participants[j].MemberId,
                        Status = MatchStatus.Scheduled,
                        IsRanked = true
                    };
                    matches.Add(match);
                }
            }
        }

        _context.Matches.AddRange(matches);
        tournament.Status = TournamentStatus.DrawCompleted;
        await _context.SaveChangesAsync();

        return matches;
    }

    public async Task<bool> UpdateMatchResultAsync(int matchId, int score1, int score2, string? details = null)
    {
        var match = await _context.Matches
            .Include(m => m.Tournament)
            .FirstOrDefaultAsync(m => m.Id == matchId);

        if (match == null)
            return false;

        match.Score1 = score1;
        match.Score2 = score2;
        match.Details = details;
        match.WinningSide = score1 > score2 ? WinningSide.Team1 : WinningSide.Team2;
        match.Status = MatchStatus.Finished;

        await _context.SaveChangesAsync();

        // TODO: Update DUPR rankings if IsRanked

        return true;
    }
}
