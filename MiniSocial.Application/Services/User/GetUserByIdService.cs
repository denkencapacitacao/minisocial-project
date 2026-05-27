using MiniSocial.Application.DTOs.User;
using MiniSocial.Application.Interfaces.User;
using MiniSocial.Domain.Interfaces.Repositories;

namespace MiniSocial.Application.Services.User;

public class GetUserByIdService : IGetUserById
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public GetUserByIdResponse Execute(int id)
    {
    }
}