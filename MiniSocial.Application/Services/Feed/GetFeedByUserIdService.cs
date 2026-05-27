using MiniSocial.Application.DTOs.Feed;
using MiniSocial.Application.Interfaces.Feed;
using MiniSocial.Domain.Interfaces.Repositories;

namespace MiniSocial.Application.Services.Feed;

public class GetFeedByUserIdService : IGetFeedByUserId
{
    private readonly IFeedRepository _feedRepository;
    private readonly IUserRepository _userRepository;

    public GetFeedByUserIdService(IFeedRepository feedRepository, IUserRepository userRepository)
    {
        _feedRepository = feedRepository;
        _userRepository = userRepository;
    }

    public List<FeedItemResponse> Execute(int userId)
    {
        if (_userRepository.GetById(userId) == null)
            throw new Exception("User not found");

        return _feedRepository.GetByUserId(userId)
            .Select(item => new FeedItemResponse()
            {
                PostId = item.PostId,
                Username = item.Username,
                Content = item.Content,
                CreatedAt = item.CreatedAt,
                CommentsCount = item.CommentsCount,
                ReactionsCount = item.ReactionsCount
            })
            .ToList();
    }
}

