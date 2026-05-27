using MiniSocial.Application.DTOs.Post;
using MiniSocial.Application.Interfaces.Post;
using MiniSocial.Domain.Interfaces.Repositories;

namespace MiniSocial.Application.Services.Post;

public class GetPostsByUserIdService : IGetPostsByUserId
{
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;

    public GetPostsByUserIdService(IPostRepository postRepository, IUserRepository userRepository)
    {
        _postRepository = postRepository;
        _userRepository = userRepository;
    }

    public List<PostResponse> Execute(int userId)
    {
        Domain.Entities.User? user = _userRepository.GetById(userId);
        if (user == null)
            throw new Exception("User not found");

        return _postRepository.GetByUserId(userId)
            .Select(post => new PostResponse()
            {
                Id = post.Id,
                UserId = post.UserId,
                Username = user.Username,
                Content = post.Content,
                CreatedAt = post.CreatedAt
            })
            .ToList();
    }
}

