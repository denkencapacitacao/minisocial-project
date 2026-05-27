using MiniSocial.Application.DTOs.Post;

namespace MiniSocial.Application.Interfaces.Post;

public interface IGetPostById
{
    public PostResponse Execute(int id);
}

