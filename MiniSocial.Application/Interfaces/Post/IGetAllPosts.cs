using MiniSocial.Application.DTOs.Post;

namespace MiniSocial.Application.Interfaces.Post;

public interface IGetAllPosts
{
    public List<PostResponse> Execute();
}

