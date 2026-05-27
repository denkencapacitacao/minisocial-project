namespace MiniSocial.Domain.Entities;

public class FeedItem
{
    public int PostId { get; set; }
    public required string Username { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CommentsCount { get; set; }
    public int ReactionsCount { get; set; }
}

