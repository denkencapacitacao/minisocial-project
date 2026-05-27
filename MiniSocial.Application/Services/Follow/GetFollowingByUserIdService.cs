using MiniSocial.Application.DTOs.User;
using MiniSocial.Application.Interfaces.Follow;
using MiniSocial.Domain.Interfaces.Repositories;

namespace MiniSocial.Application.Services.Follow;

public class GetFollowingByUserIdService : IGetFollowingByUserId
{
    private readonly IFollowRepository _followRepository;
    private readonly IUserRepository _userRepository;

    public GetFollowingByUserIdService(IFollowRepository followRepository, IUserRepository userRepository)
    {
        _followRepository = followRepository;
        _userRepository = userRepository;
    }

    public List<UserResponse> Execute(int userId)
    {
        if (_userRepository.GetById(userId) == null)
            throw new Exception("User not found");

        return _followRepository.GetByFollowerId(userId)
            .Select(follow => _userRepository.GetById(follow.FollowedId))
            .Where(user => user != null)
            .Select(user => new UserResponse()
            {
                Id = user!.Id,
                Name = user.Name,
                Username = user.Username,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            })
            .ToList();
    }
}

