using System.ComponentModel.DataAnnotations;

namespace MiniSocial.Application.DTOs.Comment;

public class CreateCommentRequest
{
    [Range(1, int.MaxValue)]
    public int PostId { get; set; }

    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Required]
    public required string Content { get; set; }
}

