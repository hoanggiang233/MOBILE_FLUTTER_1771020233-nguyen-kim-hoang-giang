namespace PcmBackend.Core.Entities;

public class TournamentParticipant
{
    public int Id { get; set; }
    public int TournamentId { get; set; }
    public int MemberId { get; set; }
    public string? TeamName { get; set; }
    public bool PaymentCompleted { get; set; }
    public int? TransactionId { get; set; }
    public DateTime JoinedAt { get; set; }
    
    // Navigation
    public Tournament Tournament { get; set; } = null!;
    public Member Member { get; set; } = null!;
    public WalletTransaction? Transaction { get; set; }
}
