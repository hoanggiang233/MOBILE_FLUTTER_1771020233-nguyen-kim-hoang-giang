using PcmBackend.Core.Enums;

namespace PcmBackend.Core.Entities;

public class Member
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public DateTime JoinDate { get; set; }
    public double RankLevel { get; set; } // DUPR rating
    public bool IsActive { get; set; }
    
    // Wallet fields
    public decimal WalletBalance { get; set; }
    public MemberTier Tier { get; set; }
    public decimal TotalSpent { get; set; }
    public string? AvatarUrl { get; set; }
    
    // Navigation properties
    public ApplicationUser User { get; set; } = null!;
    public ICollection<WalletTransaction> Transactions { get; set; } = new List<WalletTransaction>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<TournamentParticipant> TournamentParticipations { get; set; } = new List<TournamentParticipant>();
}
