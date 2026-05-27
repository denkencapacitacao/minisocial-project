using MiniSocial.Application.DTOs.Feed;

namespace MiniSocial.Application.Interfaces.Feed;

public interface IGetFeedByUserId
{
    public List<FeedItemResponse> Execute(int userId);
}

