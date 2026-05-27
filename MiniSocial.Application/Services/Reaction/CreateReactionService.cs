using MiniSocial.Application.DTOs.Reaction;
using MiniSocial.Application.Interfaces.Reaction;
using MiniSocial.Domain.Interfaces.Repositories;
using MiniSocial.Domain.Interfaces.Utils;

namespace MiniSocial.Application.Services.Reaction;

public class CreateReactionService : ICreateReaction
{
    private readonly IReactionRepository _reactionRepository;
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateReactionService(
        IReactionRepository reactionRepository,
        IPostRepository postRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _reactionRepository = reactionRepository;
        _postRepository = postRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public ReactionResponse Execute(CreateReactionRequest request)
    {
        if (_postRepository.GetById(request.PostId) == null)
            throw new Exception("Post not found");

        Domain.Entities.User? user = _userRepository.GetById(request.UserId);
        if (user == null)
            throw new Exception("User not found");

        if (_reactionRepository.Exists(request.PostId, request.UserId))
            throw new Exception("User already reacted to this post");

        Domain.Entities.Reaction reaction = new()
        {
            PostId = request.PostId,
            UserId = request.UserId,
            Type = request.Type
        };

        reaction.Validate();

        Domain.Entities.Reaction createdReaction = _reactionRepository.Create(reaction);
        _unitOfWork.Commit();
        createdReaction.TrackId();

        return new ReactionResponse()
        {
            Id = createdReaction.Id,
            PostId = createdReaction.PostId,
            UserId = createdReaction.UserId,
            Username = user.Username,
            Type = createdReaction.Type.ToString(),
            CreatedAt = createdReaction.CreatedAt
        };
    }
}