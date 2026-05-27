using MiniSocial.Application.DTOs.Comment;
using MiniSocial.Application.Interfaces.Comment;
using MiniSocial.Domain.Interfaces.Repositories;

namespace MiniSocial.Application.Services.Comment;

public class GetCommentsByPostIdService : IGetCommentsByPostId
{
    private readonly ICommentRepository _commentRepository;
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;

    public GetCommentsByPostIdService(ICommentRepository commentRepository, IPostRepository postRepository, IUserRepository userRepository)
    {
        _commentRepository = commentRepository;
        _postRepository = postRepository;
        _userRepository = userRepository;
    }

    public List<CommentResponse> Execute(int postId)
    {
        if (_postRepository.GetById(postId) == null)
            throw new Exception("Post not found");

        return _commentRepository.GetByPostId(postId)
            .Select(comment =>
            {
                Domain.Entities.User? user = _userRepository.GetById(comment.UserId);
                return new CommentResponse()
                {
                    Id = comment.Id,
                    PostId = comment.PostId,
                    UserId = comment.UserId,
                    Username = user?.Username ?? string.Empty,
                    Content = comment.Content,
                    CreatedAt = comment.CreatedAt
                };
            })
            .ToList();
    }
}

