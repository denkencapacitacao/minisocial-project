using MiniSocial.Domain.Entities;

namespace MiniSocial.Domain.Interfaces.Repositories;

public interface IUserRepository
{
    public User Create(User user);
    public List<User> GetAll();
    public User? GetById(int id);
    public bool UsernameExists(string username);
    public bool EmailExists(string email);
    public User? Update(User user);
    public void Delete(int id);
}