using MiniSocial.Application.DTOs.User;

namespace MiniSocial.Application.Interfaces.User;

public interface IGetUserById
{
    public GetUserByIdResponse Execute(int id);
}