using MiniSocial.Application.DTOs.Reaction;

namespace MiniSocial.Application.Interfaces.Reaction;

public interface IGetReactionsByPostId
{
    public List<ReactionResponse> Execute(int postId);
}

