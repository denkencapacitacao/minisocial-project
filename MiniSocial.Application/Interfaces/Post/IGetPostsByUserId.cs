using MiniSocial.Application.DTOs.Post;

namespace MiniSocial.Application.Interfaces.Post;

public interface IGetPostsByUserId
{
    public List<PostResponse> Execute(int userId);
}

