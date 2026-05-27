using MiniSocial.Application.DTOs.User;
using MiniSocial.Application.Interfaces.User;
using MiniSocial.Domain.Interfaces.Repositories;

namespace MiniSocial.Application.Services.User;

public class GetAllUsersService : IGetAllUsers
{
    private readonly IUserRepository _userRepository;

    public GetAllUsersService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public List<UserResponse> Execute()
    {
        List<Domain.Entities.User> users = _userRepository.GetAll();

        return users.Select(user => new UserResponse()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Username = user.Username,
            CreatedAt = user.CreatedAt
        }).ToList();
    }
}

