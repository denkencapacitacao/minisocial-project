namespace MiniSocial.Application.DTOs.User;

public class GetUserByIdResponse
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
    public DateTime CreatedAt { get; set; }
}