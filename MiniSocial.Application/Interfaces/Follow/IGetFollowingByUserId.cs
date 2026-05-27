using MiniSocial.Application.DTOs.User;

namespace MiniSocial.Application.Interfaces.Follow;

public interface IGetFollowingByUserId
{
    public List<UserResponse> Execute(int userId);
}

