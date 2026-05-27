using MiniSocial.Domain.Entities;

namespace MiniSocial.Domain.Interfaces.Repositories;

public interface IFeedRepository
{
    public List<FeedItem> GetByUserId(int userId);
}

