using MiniSocial.Domain.Entities;

namespace MiniSocial.Domain.Interfaces.Repositories;

public interface ICommentRepository
{
    public Comment Create(Comment comment);
    public List<Comment> GetByPostId(int postId);
}

