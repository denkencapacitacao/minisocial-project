using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSocial.Infrastructure.Data.Models;

[Table("users")]
public class EFCUser
{
    [Column("id")]
    public int Id { get; set; }
    
    [Column("name")]
    public required string Name { get; set; }
    
    [Column("username")]
    public required string Username { get; set; }
    
    [Column("email")]
    public required string Email { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}