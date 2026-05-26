using Microsoft.EntityFrameworkCore;
using MiniSocial.Infrastructure.Data.Models;

namespace MiniSocial.Infrastructure.Data;

public class MiniSocialDbContext : DbContext
{
    public MiniSocialDbContext(DbContextOptions options) : base(options)
    {
    }
    
    public DbSet<EFCUser> Users { get; set; }
    public DbSet<EFCFollow> Follows { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.Entity<EFCUser>().HasKey(e => e.Id);

        builder.Entity<EFCFollow>().HasKey(e => e.Id);
        builder.Entity<EFCFollow>()
            .HasOne<EFCUser>()
            .WithMany()
            .HasForeignKey(e => e.FollowedId);
        builder.Entity<EFCFollow>()
            .HasOne<EFCUser>()
            .WithMany()
            .HasForeignKey(e => e.FollowerId);
    }
}