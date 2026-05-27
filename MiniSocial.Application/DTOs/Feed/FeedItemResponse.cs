namespace MiniSocial.Application.DTOs.Feed;

public class FeedItemResponse
{
    public int PostId { get; set; }
    public required string Username { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CommentsCount { get; set; }
    public int ReactionsCount { get; set; }
}

