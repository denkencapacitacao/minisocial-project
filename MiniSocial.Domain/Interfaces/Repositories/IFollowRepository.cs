using MiniSocial.Domain.Entities;

namespace MiniSocial.Domain.Interfaces.Repositories;

public interface IFollowRepository
{
    public Follow Create(Follow follow);
    public List<Follow> GetByFollowerId(int followerId);
    public bool Exists(int followerId, int followedId);
}

