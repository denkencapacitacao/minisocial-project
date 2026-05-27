using MiniSocial.Application.DTOs.Reaction;
using MiniSocial.Application.Interfaces.Reaction;
using MiniSocial.Domain.Interfaces.Repositories;

namespace MiniSocial.Application.Services.Reaction;

public class GetReactionsByPostIdService : IGetReactionsByPostId
{
    private readonly IReactionRepository _reactionRepository;
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;

    public GetReactionsByPostIdService(
        IReactionRepository reactionRepository,
        IPostRepository postRepository,
        IUserRepository userRepository)
    {
        _reactionRepository = reactionRepository;
        _postRepository = postRepository;
        _userRepository = userRepository;
    }

    public List<ReactionResponse> Execute(int postId)
    {
        if (_postRepository.GetById(postId) == null)
            throw new Exception("Post not found");

        return _reactionRepository.GetByPostId(postId)
            .Select(reaction =>
            {
                Domain.Entities.User? user = _userRepository.GetById(reaction.UserId);
                return new ReactionResponse()
                {
                    Id = reaction.Id,
                    PostId = reaction.PostId,
                    UserId = reaction.UserId,
                    Username = user?.Username ?? string.Empty,
                    Type = reaction.Type.ToString(),
                    CreatedAt = reaction.CreatedAt
                };
            })
            .ToList();
    }
}