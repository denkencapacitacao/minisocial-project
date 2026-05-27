using System.ComponentModel.DataAnnotations;
using MiniSocial.Domain.Enums;

namespace MiniSocial.Application.DTOs.Reaction;

public class CreateReactionRequest
{
    [Range(1, int.MaxValue)]
    public int PostId { get; set; }

    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    public ReactionType Type { get; set; }
}

