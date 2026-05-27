using MiniSocial.Domain.Entities;
using MiniSocial.Domain.Interfaces.Repositories;
using MiniSocial.Infrastructure.Data.Models;

namespace MiniSocial.Infrastructure.Data.Repositories;

public class EFCReactionRepository : IReactionRepository
{
    private readonly MiniSocialDbContext _dbContext;

    public EFCReactionRepository(MiniSocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Reaction Create(Reaction reaction)
    {
        EFCReaction efcReaction = new()
        {
            PostId = reaction.PostId,
            UserId = reaction.UserId,
            Type = reaction.Type,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Reactions.Add(efcReaction);

        Reaction newReaction = new()
        {
            Id = efcReaction.Id,
            PostId = efcReaction.PostId,
            UserId = efcReaction.UserId,
            Type = efcReaction.Type,
            CreatedAt = efcReaction.CreatedAt
        };

        newReaction.TrackDbModel(efcReaction);

        return newReaction;
    }

    public List<Reaction> GetByPostId(int postId)
    {
        return _dbContext.Reactions
            .Where(reaction => reaction.PostId == postId)
            .OrderBy(reaction => reaction.CreatedAt)
            .Select(reaction => new Reaction()
            {
                Id = reaction.Id,
                PostId = reaction.PostId,
                UserId = reaction.UserId,
                Type = reaction.Type,
                CreatedAt = reaction.CreatedAt
            })
            .ToList();
    }

    public bool Exists(int postId, int userId)
    {
        return _dbContext.Reactions.Any(reaction => reaction.PostId == postId && reaction.UserId == userId);
    }
}

