using MiniSocial.Application.DTOs.Comment;
using MiniSocial.Application.Interfaces.Comment;
using MiniSocial.Domain.Interfaces.Repositories;
using MiniSocial.Domain.Interfaces.Utils;

namespace MiniSocial.Application.Services.Comment;

public class CreateCommentService : ICreateComment
{
    private readonly ICommentRepository _commentRepository;
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCommentService(
        ICommentRepository commentRepository,
        IPostRepository postRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _commentRepository = commentRepository;
        _postRepository = postRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public CommentResponse Execute(CreateCommentRequest request)
    {
        if (_postRepository.GetById(request.PostId) == null)
            throw new Exception("Post not found");

        Domain.Entities.User? user = _userRepository.GetById(request.UserId);
        if (user == null)
            throw new Exception("User not found");

        Domain.Entities.Comment comment = new()
        {
            PostId = request.PostId,
            UserId = request.UserId,
            Content = request.Content
        };

        comment.Validate();

        Domain.Entities.Comment createdComment = _commentRepository.Create(comment);
        _unitOfWork.Commit();
        createdComment.TrackId();

        return new CommentResponse()
        {
            Id = createdComment.Id,
            PostId = createdComment.PostId,
            UserId = createdComment.UserId,
            Username = user.Username,
            Content = createdComment.Content,
            CreatedAt = createdComment.CreatedAt
        };
    }
}