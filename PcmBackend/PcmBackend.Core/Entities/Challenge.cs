using PcmBackend.Core.Enums;

namespace PcmBackend.Core.Entities;

public class Challenge
{
    public int Id { get; set; }
    public int ChallengerId { get; set; }
    public int OpponentId { get; set; }
    public DateTime MatchDate { get; set; }
    public string? Description { get; set; }
    public decimal WagerAmount { get; set; }
    public ChallengeStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    public Member Challenger { get; set; } = null!;
    public Member Opponent { get; set; } = null!;
}
