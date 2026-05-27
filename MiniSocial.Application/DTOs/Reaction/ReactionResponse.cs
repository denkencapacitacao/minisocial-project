namespace MiniSocial.Application.DTOs.Reaction;

public class ReactionResponse
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public int UserId { get; set; }
    public required string Username { get; set; }
    public required string Type { get; set; }
    public DateTime CreatedAt { get; set; }
}

