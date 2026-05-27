using Microsoft.EntityFrameworkCore;
using MiniSocial.Infrastructure.Data.Models;

namespace MiniSocial.Infrastructure.Data;

public class MiniSocialDbContext : DbContext
{
    public MiniSocialDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<EFCUser> Users { get; set; }
    public DbSet<EFCPost> Posts { get; set; }
    public DbSet<EFCComment> Comments { get; set; }
    public DbSet<EFCReaction> Reactions { get; set; }
    public DbSet<EFCFollow> Follows { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<EFCUser>().HasKey(e => e.Id);
        builder.Entity<EFCUser>().HasIndex(e => e.Username).IsUnique();
        builder.Entity<EFCUser>().HasIndex(e => e.Email).IsUnique();

        builder.Entity<EFCPost>().HasKey(e => e.Id);
        builder.Entity<EFCPost>()
            .HasOne<EFCUser>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<EFCComment>().HasKey(e => e.Id);
        builder.Entity<EFCComment>()
            .HasOne<EFCPost>()
            .WithMany()
            .HasForeignKey(e => e.PostId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<EFCComment>()
            .HasOne<EFCUser>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<EFCReaction>().HasKey(e => e.Id);
        builder.Entity<EFCReaction>()
            .Property(e => e.Type)
            .HasConversion<string>();
        builder.Entity<EFCReaction>()
            .HasOne<EFCPost>()
            .WithMany()
            .HasForeignKey(e => e.PostId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<EFCReaction>()
            .HasOne<EFCUser>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<EFCReaction>()
            .HasIndex(e => new { e.UserId, e.PostId })
            .IsUnique();

        builder.Entity<EFCFollow>().HasKey(e => e.Id);
        builder.Entity<EFCFollow>()
            .HasIndex(e => new { e.FollowerId, e.FollowedId })
            .IsUnique();
        builder.Entity<EFCFollow>()
            .HasOne<EFCUser>()
            .WithMany()
            .HasForeignKey(e => e.FollowedId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<EFCFollow>()
            .HasOne<EFCUser>()
            .WithMany()
            .HasForeignKey(e => e.FollowerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}