using System.ComponentModel.DataAnnotations.Schema;
using MiniSocial.Domain.Enums;

namespace MiniSocial.Infrastructure.Data.Models;

[Table("reactions")]
public class EFCReaction
{
    [Column("id")]
    public int Id { get; set; }

    [Column("post_id")]
    public int PostId { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("type")]
    public ReactionType Type { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

