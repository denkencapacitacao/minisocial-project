using MiniSocial.Application.DTOs.Follow;
using MiniSocial.Application.Interfaces.Follow;
using MiniSocial.Domain.Interfaces.Repositories;
using MiniSocial.Domain.Interfaces.Utils;

namespace MiniSocial.Application.Services.Follow;

public class FollowUserService : IFollowUser
{
    private readonly IFollowRepository _followRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public FollowUserService(IFollowRepository followRepository, IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _followRepository = followRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public FollowResponse Execute(FollowUserRequest request)
    {
        if (_userRepository.GetById(request.FollowerId) == null)
            throw new Exception("Follower user not found");

        if (_userRepository.GetById(request.FollowedId) == null)
            throw new Exception("Followed user not found");

        Domain.Entities.Follow follow = new()
        {
            FollowerId = request.FollowerId,
            FollowedId = request.FollowedId
        };

        follow.Validate();

        if (_followRepository.Exists(request.FollowerId, request.FollowedId))
            throw new Exception("User already follows this user");

        Domain.Entities.Follow createdFollow = _followRepository.Create(follow);
        _unitOfWork.Commit();
        createdFollow.TrackId();

        return new FollowResponse()
        {
            Id = createdFollow.Id,
            FollowerId = createdFollow.FollowerId,
            FollowedId = createdFollow.FollowedId,
            CreatedAt = createdFollow.CreatedAt
        };
    }
}

