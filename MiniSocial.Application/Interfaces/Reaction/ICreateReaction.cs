using MiniSocial.Application.DTOs.Reaction;

namespace MiniSocial.Application.Interfaces.Reaction;

public interface ICreateReaction
{
    public ReactionResponse Execute(CreateReactionRequest request);
}

