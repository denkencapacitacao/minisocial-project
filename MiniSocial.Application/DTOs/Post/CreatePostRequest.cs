using System.ComponentModel.DataAnnotations;

namespace MiniSocial.Application.DTOs.Post;

public class CreatePostRequest
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Required]
    public required string Content { get; set; }
}

