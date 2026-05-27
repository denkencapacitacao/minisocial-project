using MiniSocial.Domain.Entities;
using MiniSocial.Domain.Interfaces.Repositories;
using MiniSocial.Infrastructure.Data.Models;

namespace MiniSocial.Infrastructure.Data.Repositories;

public class EFCFollowRepository : IFollowRepository
{
    private readonly MiniSocialDbContext _dbContext;

    public EFCFollowRepository(MiniSocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Follow Create(Follow follow)
    {
        EFCFollow efcFollow = new()
        {
            FollowerId = follow.FollowerId,
            FollowedId = follow.FollowedId,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Follows.Add(efcFollow);

        Follow newFollow = new()
        {
            Id = efcFollow.Id,
            FollowerId = efcFollow.FollowerId,
            FollowedId = efcFollow.FollowedId,
            CreatedAt = efcFollow.CreatedAt
        };

        newFollow.TrackDbModel(efcFollow);

        return newFollow;
    }

    public List<Follow> GetByFollowerId(int followerId)
    {
        return _dbContext.Follows
            .Where(follow => follow.FollowerId == followerId)
            .OrderBy(follow => follow.CreatedAt)
            .Select(follow => new Follow()
            {
                Id = follow.Id,
                FollowerId = follow.FollowerId,
                FollowedId = follow.FollowedId,
                CreatedAt = follow.CreatedAt
            })
            .ToList();
    }

    public bool Exists(int followerId, int followedId)
    {
        return _dbContext.Follows.Any(follow => follow.FollowerId == followerId && follow.FollowedId == followedId);
    }
}

