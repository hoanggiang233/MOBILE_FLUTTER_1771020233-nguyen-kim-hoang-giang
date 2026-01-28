using PcmBackend.Core.Enums;

namespace PcmBackend.Core.Entities;

public class Match
{
    public int Id { get; set; }
    public int? TournamentId { get; set; }
    public string? RoundName { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan? StartTime { get; set; }
    
    // Participants
    public int Team1_Player1Id { get; set; }
    public int? Team1_Player2Id { get; set; }
    public int Team2_Player1Id { get; set; }
    public int? Team2_Player2Id { get; set; }
    
    // Results
    public int? Score1 { get; set; }
    public int? Score2 { get; set; }
    public string? Details { get; set; } // JSON: set scores
    public WinningSide? WinningSide { get; set; }
    public bool IsRanked { get; set; }
    public MatchStatus Status { get; set; }
    
    // Navigation
    public Tournament? Tournament { get; set; }
}
