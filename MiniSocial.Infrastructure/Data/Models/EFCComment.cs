using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSocial.Infrastructure.Data.Models;

[Table("comments")]
public class EFCComment
{
    [Column("id")]
    public int Id { get; set; }

    [Column("post_id")]
    public int PostId { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("content")]
    public required string Content { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

