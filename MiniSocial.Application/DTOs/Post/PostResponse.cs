namespace MiniSocial.Application.DTOs.Post;

public class PostResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public required string Username { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; }
}

