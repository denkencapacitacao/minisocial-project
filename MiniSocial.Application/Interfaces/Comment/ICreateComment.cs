using MiniSocial.Application.DTOs.Comment;

namespace MiniSocial.Application.Interfaces.Comment;

public interface ICreateComment
{
    public CommentResponse Execute(CreateCommentRequest request);
}

