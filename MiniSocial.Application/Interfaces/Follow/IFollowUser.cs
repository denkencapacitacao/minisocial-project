using MiniSocial.Application.DTOs.Follow;

namespace MiniSocial.Application.Interfaces.Follow;

public interface IFollowUser
{
    public FollowResponse Execute(FollowUserRequest request);
}

