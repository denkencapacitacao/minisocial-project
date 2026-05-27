using MiniSocial.Domain.Entities;

namespace MiniSocial.Domain.Interfaces.Repositories;

public interface IPostRepository
{
    public Post Create(Post post);
    public List<Post> GetAll();
    public Post? GetById(int id);
    public List<Post> GetByUserId(int userId);
}

