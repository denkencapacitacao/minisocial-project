using MiniSocial.Application.DTOs.Post;
using MiniSocial.Application.Interfaces.Post;
using MiniSocial.Domain.Interfaces.Repositories;

namespace MiniSocial.Application.Services.Post;

public class GetAllPostsService : IGetAllPosts
{
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;

    public GetAllPostsService(
        IPostRepository postRepository,
        IUserRepository userRepository)
    {
        _postRepository = postRepository;
        _userRepository = userRepository;
    }

    public List<PostResponse> Execute()
    {
        return _postRepository.GetAll()
            .Select(post =>
            {
                Domain.Entities.User? user = _userRepository.GetById(post.UserId);
                return new PostResponse()
                {
                    Id = post.Id,
                    UserId = post.UserId,
                    Username = user?.Username ?? string.Empty,
                    Content = post.Content,
                    CreatedAt = post.CreatedAt
                };
            })
            .ToList();
    }
}