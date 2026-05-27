using MiniSocial.Domain.Entities;
using MiniSocial.Domain.Interfaces.Repositories;
using MiniSocial.Infrastructure.Data.Models;

namespace MiniSocial.Infrastructure.Data.Repositories;

public class EFCCommentRepository : ICommentRepository
{
    private readonly MiniSocialDbContext _dbContext;

    public EFCCommentRepository(MiniSocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Comment Create(Comment comment)
    {
        EFCComment efcComment = new()
        {
            PostId = comment.PostId,
            UserId = comment.UserId,
            Content = comment.Content,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Comments.Add(efcComment);

        Comment newComment = new()
        {
            Id = efcComment.Id,
            PostId = efcComment.PostId,
            UserId = efcComment.UserId,
            Content = efcComment.Content,
            CreatedAt = efcComment.CreatedAt
        };

        newComment.TrackDbModel(efcComment);

        return newComment;
    }

    public List<Comment> GetByPostId(int postId)
    {
        return _dbContext.Comments
            .Where(comment => comment.PostId == postId)
            .OrderBy(comment => comment.CreatedAt)
            .Select(comment => new Comment()
            {
                Id = comment.Id,
                PostId = comment.PostId,
                UserId = comment.UserId,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt
            })
            .ToList();
    }
}

