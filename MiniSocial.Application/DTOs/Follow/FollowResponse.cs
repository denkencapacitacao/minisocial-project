namespace MiniSocial.Application.DTOs.Follow;

public class FollowResponse
{
    public int Id { get; set; }
    public int FollowerId { get; set; }
    public int FollowedId { get; set; }
    public DateTime CreatedAt { get; set; }
}

