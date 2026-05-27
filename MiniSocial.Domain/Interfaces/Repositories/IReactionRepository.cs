using MiniSocial.Domain.Entities;

namespace MiniSocial.Domain.Interfaces.Repositories;

public interface IReactionRepository
{
    public Reaction Create(Reaction reaction);
    public List<Reaction> GetByPostId(int postId);
    public bool Exists(int postId, int userId);
}

