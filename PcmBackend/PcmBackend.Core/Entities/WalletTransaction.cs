using PcmBackend.Core.Enums;

namespace PcmBackend.Core.Entities;

public class WalletTransaction
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public TransactionStatus Status { get; set; }
    public string? RelatedId { get; set; } // Booking/Tournament ID
    public string? Description { get; set; }
    public PaymentMethod Method { get; set; } // Add this line
    public string? ProofImageUrl { get; set; } // For deposit proof
    public DateTime CreatedDate { get; set; }
    
    // Navigation
    public Member Member { get; set; } = null!;
}
