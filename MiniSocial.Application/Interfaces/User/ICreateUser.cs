using MiniSocial.Application.DTOs.User;

namespace MiniSocial.Application.Interfaces.User;

public interface ICreateUser
{
    public CreateUserResponse Execute(CreateUserRequest request);
}