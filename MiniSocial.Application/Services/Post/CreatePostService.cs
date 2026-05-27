using MiniSocial.Application.DTOs.Post;
using MiniSocial.Application.Interfaces.Post;
using MiniSocial.Domain.Interfaces.Repositories;
using MiniSocial.Domain.Interfaces.Utils;

namespace MiniSocial.Application.Services.Post;

public class CreatePostService : ICreatePost
{
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePostService(
        IPostRepository postRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _postRepository = postRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public PostResponse Execute(CreatePostRequest request)
    {
        Domain.Entities.User? user = _userRepository.GetById(request.UserId);
        if (user == null)
            throw new Exception("User not found");

        Domain.Entities.Post post = new()
        {
            UserId = request.UserId,
            Content = request.Content
        };

        post.Validate();

        Domain.Entities.Post createdPost = _postRepository.Create(post);
        _unitOfWork.Commit();
        createdPost.TrackId();

        return new PostResponse()
        {
            Id = createdPost.Id,
            UserId = createdPost.UserId,
            Username = user.Username,
            Content = createdPost.Content,
            CreatedAt = createdPost.CreatedAt
        };
    }
}