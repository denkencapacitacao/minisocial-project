using System.ComponentModel.DataAnnotations;

namespace MiniSocial.Application.DTOs.User;

public class CreateUserRequest
{
    [StringLength(120)]
    public required string Name { get; set; }
    
    [StringLength(150)]
    [EmailAddress]
    public required string Email { get; set; }
    
    [StringLength(50)]
    public required string Username { get; set; }
}