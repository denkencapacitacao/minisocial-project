namespace MiniSocial.Domain.Interfaces.Utils;

public interface IUnitOfWork
{
    public void Commit();
}