using Lexora.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lexora.Infrastructure.Data.Context;

public class LexoraDbContext : DbContext
{
    public LexoraDbContext(DbContextOptions<LexoraDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<EmailVerificationToken> EmailVerificationTokens => Set<EmailVerificationToken>();
    public DbSet<RewriteHistory> RewriteHistory => Set<RewriteHistory>();
    public DbSet<TokenTransaction> TokenTransactions => Set<TokenTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Users
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasMany(e => e.RefreshTokens).WithOne(rt => rt.User).HasForeignKey(rt => rt.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.VerificationTokens).WithOne(vt => vt.User).HasForeignKey(vt => vt.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.RewriteHistory).WithOne(rh => rh.User).HasForeignKey(rh => rh.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.TokenTransactions).WithOne(tt => tt.User).HasForeignKey(tt => tt.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // RefreshTokens
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.TokenHash).IsUnique();
        });

        // EmailVerificationTokens
        modelBuilder.Entity<EmailVerificationToken>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.TokenHash).IsUnique();
        });

        // RewriteHistory
        modelBuilder.Entity<RewriteHistory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.CreatedAt);
        });

        // TokenTransactions
        modelBuilder.Entity<TokenTransaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.UserId);
        });
    }
}