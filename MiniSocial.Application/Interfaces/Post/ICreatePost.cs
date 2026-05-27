using MiniSocial.Application.DTOs.Post;

namespace MiniSocial.Application.Interfaces.Post;

public interface ICreatePost
{
    public PostResponse Execute(CreatePostRequest request);
}

