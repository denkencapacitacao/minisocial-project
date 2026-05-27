using MiniSocial.Application.DTOs.Post;
using MiniSocial.Application.Interfaces.Post;
using MiniSocial.Domain.Interfaces.Repositories;

namespace MiniSocial.Application.Services.Post;

public class GetPostByIdService : IGetPostById
{
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;

    public GetPostByIdService(IPostRepository postRepository, IUserRepository userRepository)
    {
        _postRepository = postRepository;
        _userRepository = userRepository;
    }

    public PostResponse Execute(int id)
    {
        Domain.Entities.Post? post = _postRepository.GetById(id);
        if (post == null)
            throw new Exception("Post not found");

        Domain.Entities.User? user = _userRepository.GetById(post.UserId);
        if (user == null)
            throw new Exception("User not found");

        return new PostResponse()
        {
            Id = post.Id,
            UserId = post.UserId,
            Username = user.Username,
            Content = post.Content,
            CreatedAt = post.CreatedAt
        };
    }
}

