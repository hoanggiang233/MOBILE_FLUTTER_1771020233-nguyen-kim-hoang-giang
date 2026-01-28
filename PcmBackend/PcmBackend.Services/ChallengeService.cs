using Microsoft.EntityFrameworkCore;
using PcmBackend.Core.Entities;
using PcmBackend.Core.Enums;
using PcmBackend.Infrastructure.Data;

namespace PcmBackend.Services;

public interface IChallengeService
{
    Task<Challenge> CreateChallengeAsync(int challengerId, int opponentId, DateTime matchDate, decimal wagerAmount, string? description);
    Task<List<Challenge>> GetMyChallengesAsync(int memberId);
    Task<bool> AcceptChallengeAsync(int challengeId, int memberId);
    Task<bool> RejectChallengeAsync(int challengeId, int memberId);
}

public class ChallengeService : IChallengeService
{
    private readonly ApplicationDbContext _context;

    public ChallengeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Challenge> CreateChallengeAsync(int challengerId, int opponentId, DateTime matchDate, decimal wagerAmount, string? description)
    {
        var challenge = new Challenge
        {
            ChallengerId = challengerId,
            OpponentId = opponentId,
            MatchDate = matchDate,
            WagerAmount = wagerAmount,
            Description = description,
            Status = ChallengeStatus.Pending,
            CreatedAt = DateTime.Now
        };

        _context.Challenges.Add(challenge);
        await _context.SaveChangesAsync();

        return challenge;
    }

    public async Task<List<Challenge>> GetMyChallengesAsync(int memberId)
    {
        return await _context.Challenges
            .Include(c => c.Challenger)
            .Include(c => c.Opponent)
            .Where(c => c.ChallengerId == memberId || c.OpponentId == memberId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> AcceptChallengeAsync(int challengeId, int memberId)
    {
        // Only opponent can accept
        var challenge = await _context.Challenges.FindAsync(challengeId);
        if (challenge == null || challenge.OpponentId != memberId || challenge.Status != ChallengeStatus.Pending)
            return false;

        challenge.Status = ChallengeStatus.Accepted;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RejectChallengeAsync(int challengeId, int memberId)
    {
        // Only opponent can reject (or challenger cancel?) -> For now let's say only opponent rejects
        var challenge = await _context.Challenges.FindAsync(challengeId);
        if (challenge == null || challenge.OpponentId != memberId || challenge.Status != ChallengeStatus.Pending)
            return false;

        challenge.Status = ChallengeStatus.Rejected;
        await _context.SaveChangesAsync();
        return true;
    }
}
