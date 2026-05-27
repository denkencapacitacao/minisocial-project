namespace MiniSocial.Application.DTOs.Comment;

public class CommentResponse
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public int UserId { get; set; }
    public required string Username { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; }
}

