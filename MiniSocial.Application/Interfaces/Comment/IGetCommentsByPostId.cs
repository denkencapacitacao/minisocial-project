using MiniSocial.Application.DTOs.Comment;

namespace MiniSocial.Application.Interfaces.Comment;

public interface IGetCommentsByPostId
{
    public List<CommentResponse> Execute(int postId);
}

