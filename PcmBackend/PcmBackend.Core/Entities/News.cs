namespace PcmBackend.Core.Entities;

public class News
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
    public bool IsPinned { get; set; }
    public DateTime CreatedDate { get; set; }
    public string? ImageUrl { get; set; }
}
