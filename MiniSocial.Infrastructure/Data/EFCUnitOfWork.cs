using MiniSocial.Domain.Interfaces.Utils;

namespace MiniSocial.Infrastructure.Data;

public class EFCUnitOfWork : IUnitOfWork
{
    private readonly MiniSocialDbContext _dbContext;

    public EFCUnitOfWork(MiniSocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Commit()
    {
        _dbContext.SaveChanges();
    }
}