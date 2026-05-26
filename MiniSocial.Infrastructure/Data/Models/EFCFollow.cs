using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSocial.Infrastructure.Data.Models;

[Table("follows")]
public class EFCFollow
{
    [Column("id")]
    public int Id { get; set; }
    
    [Column("follower_id")]
    public int FollowerId { get; set; }
    
    [Column("followed_id")]
    public int FollowedId { get; set; }
    
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}