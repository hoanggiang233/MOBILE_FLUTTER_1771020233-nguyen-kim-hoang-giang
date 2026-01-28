namespace PcmBackend.Core.Entities;

public class Court
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; }
    public string? Description { get; set; }
    public decimal PricePerHour { get; set; }
    
    // Navigation
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
