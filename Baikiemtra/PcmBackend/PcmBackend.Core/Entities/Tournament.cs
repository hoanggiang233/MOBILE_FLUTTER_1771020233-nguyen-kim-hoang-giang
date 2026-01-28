using PcmBackend.Core.Enums;

namespace PcmBackend.Core.Entities;

public class Tournament
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public TournamentFormat Format { get; set; }
    public decimal EntryFee { get; set; }
    public decimal PrizePool { get; set; }
    public TournamentStatus Status { get; set; }
    public string? Settings { get; set; } // JSON config
    public DateTime CreatedAt { get; set; }
    
    // Navigation
    public ICollection<TournamentParticipant> Participants { get; set; } = new List<TournamentParticipant>();
    public ICollection<Match> Matches { get; set; } = new List<Match>();
}
