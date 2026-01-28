using PcmBackend.Core.Enums;

namespace PcmBackend.Core.Entities;

public class Booking
{
    public int Id { get; set; }
    public int CourtId { get; set; }
    public int MemberId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public decimal TotalPrice { get; set; }
    public int? TransactionId { get; set; }
    
    // Recurring support
    public bool IsRecurring { get; set; }
    public string? RecurrenceRule { get; set; } // "Weekly;Tue,Thu"
    public int? ParentBookingId { get; set; }
    
    public BookingStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation
    public Court Court { get; set; } = null!;
    public Member Member { get; set; } = null!;
    public WalletTransaction? Transaction { get; set; }
}
