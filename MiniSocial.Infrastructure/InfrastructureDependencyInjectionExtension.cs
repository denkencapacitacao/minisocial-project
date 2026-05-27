using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiniSocial.Domain.Interfaces.Repositories;
using MiniSocial.Domain.Interfaces.Utils;
using MiniSocial.Infrastructure.Data;
using MiniSocial.Infrastructure.Data.Repositories;

namespace MiniSocial.Infrastructure;

public static class InfrastructureDependencyInjectionExtension
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("DefaultConnection")
                                  ?? throw new Exception("DefaultConnection was not configured");
        services.AddDbContext<MiniSocialDbContext>(options => { options.UseNpgsql(connectionString); });

        services.AddScoped<IUserRepository, EFCUserRepository>();
        services.AddScoped<IPostRepository, EFCPostRepository>();
        services.AddScoped<ICommentRepository, EFCCommentRepository>();
        services.AddScoped<IReactionRepository, EFCReactionRepository>();
        services.AddScoped<IFollowRepository, EFCFollowRepository>();
        services.AddScoped<IFeedRepository>(_ => new NpgsqlFeedRepository(connectionString));

        services.AddScoped<IUnitOfWork, EFCUnitOfWork>();
    }
}