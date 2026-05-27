using MiniSocial.Domain.Entities;
using MiniSocial.Domain.Interfaces.Repositories;
using MiniSocial.Infrastructure.Data.Models;

namespace MiniSocial.Infrastructure.Data.Repositories;

public class EFCPostRepository : IPostRepository
{
    private readonly MiniSocialDbContext _dbContext;

    public EFCPostRepository(MiniSocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Post Create(Post post)
    {
        EFCPost efcPost = new()
        {
            UserId = post.UserId,
            Content = post.Content,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Posts.Add(efcPost);

        Post newPost = new()
        {
            Id = efcPost.Id,
            UserId = efcPost.UserId,
            Content = efcPost.Content,
            CreatedAt = efcPost.CreatedAt
        };

        newPost.TrackDbModel(efcPost);

        return newPost;
    }

    public List<Post> GetAll()
    {
        return _dbContext.Posts
            .OrderByDescending(post => post.CreatedAt)
            .Select(post => new Post()
            {
                Id = post.Id,
                UserId = post.UserId,
                Content = post.Content,
                CreatedAt = post.CreatedAt
            })
            .ToList();
    }

    public Post? GetById(int id)
    {
        EFCPost? post = _dbContext.Posts.FirstOrDefault(post => post.Id == id);
        if (post == null)
            return null;

        return new Post()
        {
            Id = post.Id,
            UserId = post.UserId,
            Content = post.Content,
            CreatedAt = post.CreatedAt
        };
    }

    public List<Post> GetByUserId(int userId)
    {
        return _dbContext.Posts
            .Where(post => post.UserId == userId)
            .OrderByDescending(post => post.CreatedAt)
            .Select(post => new Post()
            {
                Id = post.Id,
                UserId = post.UserId,
                Content = post.Content,
                CreatedAt = post.CreatedAt
            })
            .ToList();
    }
}

