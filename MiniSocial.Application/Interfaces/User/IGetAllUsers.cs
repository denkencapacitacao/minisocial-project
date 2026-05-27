using MiniSocial.Application.DTOs.User;

namespace MiniSocial.Application.Interfaces.User;

public interface IGetAllUsers
{
    public List<UserResponse> Execute();
}

