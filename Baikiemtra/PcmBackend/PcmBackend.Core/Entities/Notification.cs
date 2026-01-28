using PcmBackend.Core.Enums;

namespace PcmBackend.Core.Entities;

public class Notification
{
    public int Id { get; set; }
    public string ReceiverId { get; set; } = null!; // UserId
    public string Message { get; set; } = null!;
    public NotificationType Type { get; set; }
    public string? LinkUrl { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedDate { get; set; }
}
