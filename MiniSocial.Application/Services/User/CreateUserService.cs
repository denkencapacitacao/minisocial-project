using MiniSocial.Application.DTOs.User;
using MiniSocial.Application.Interfaces.User;
using MiniSocial.Domain.Interfaces.Repositories;
using MiniSocial.Domain.Interfaces.Utils;

namespace MiniSocial.Application.Services.User;

public class CreateUserService : ICreateUser
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserService(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public CreateUserResponse Execute(CreateUserRequest request)
    {
        Domain.Entities.User user = new()
        {
            Name = request.Name,
            Username = request.Username,
            Email = request.Email,
        };

        user.Validate();

        if (_userRepository.UsernameExists(user.Username))
            throw new Exception("Username already exists");

        if (_userRepository.EmailExists(user.Email))
            throw new Exception("Email already exists");

        Domain.Entities.User createdUser = _userRepository.Create(user);

        _unitOfWork.Commit();
        
        createdUser.TrackId();

        return new CreateUserResponse()
        {
            Id = createdUser.Id,
            Name = createdUser.Name,
            Username = createdUser.Username,
            Email = createdUser.Email,
            CreatedAt = createdUser.CreatedAt
        };
    }
}