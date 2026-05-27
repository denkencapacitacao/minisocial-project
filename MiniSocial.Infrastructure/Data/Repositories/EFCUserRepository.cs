using MiniSocial.Domain.Entities;
using MiniSocial.Domain.Interfaces.Repositories;
using MiniSocial.Infrastructure.Data.Models;

namespace MiniSocial.Infrastructure.Data.Repositories;

public class EFCUserRepository : IUserRepository
{
    private readonly MiniSocialDbContext _dbContext;

    public EFCUserRepository(MiniSocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public User Create(User user)
    {
        EFCUser efcUser = new()
        {
            Name = user.Name,
            Email = user.Email,
            Username = user.Username,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Users.Add(efcUser);

        User newUser = new()
        {
            Id = efcUser.Id,
            Name = efcUser.Name,
            Email = efcUser.Email,
            Username = efcUser.Username,
            CreatedAt = efcUser.CreatedAt
        };
        
        newUser.TrackDbModel(efcUser);
        
        return newUser;
    }

    public List<User> GetAll()
    {
        return _dbContext.Users
            .OrderBy(user => user.CreatedAt)
            .Select(user => new User()
            {
                Id = user.Id,
                Name = user.Name,
                Username = user.Username,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            })
            .ToList();
    }

    public User? GetById(int id)
    {
        EFCUser? user = _dbContext.Users.FirstOrDefault(user => user.Id == id);

        if (user == null)
        {
            return null;
        }

        return new User()
        {
            Id = user.Id,
            Name = user.Name,
            Username = user.Username,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
    }

    public bool UsernameExists(string username)
    {
        return _dbContext.Users.Any(user => user.Username == username);
    }

    public bool EmailExists(string email)
    {
        return _dbContext.Users.Any(user => user.Email == email);
    }

    public User? Update(User user)
    {
        EFCUser? efcUser = _dbContext.Users.FirstOrDefault(usr => usr.Id == user.Id);
        if (efcUser == null)
        {
            return null;
        }

        efcUser.Name = user.Name;
        efcUser.Email = user.Email;
        efcUser.Username = user.Username;

        _dbContext.Users.Update(efcUser);

        return new User()
        {
            Id = user.Id,
            Name = user.Name,
            Username = user.Username,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
    }

    public void Delete(int id)
    {
        EFCUser? efcUser = _dbContext.Users.FirstOrDefault(user => user.Id == id);
        if (efcUser == null)
            return;

        _dbContext.Users.Remove(efcUser);
    }
}