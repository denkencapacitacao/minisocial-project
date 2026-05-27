using System.ComponentModel.DataAnnotations;

namespace MiniSocial.Application.DTOs.Follow;

public class FollowUserRequest
{
    [Range(1, int.MaxValue)]
    public int FollowerId { get; set; }

    [Range(1, int.MaxValue)]
    public int FollowedId { get; set; }
}

