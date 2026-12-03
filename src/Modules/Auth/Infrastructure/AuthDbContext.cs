using Ginecologia.Modules.Auth.Domain;
using Microsoft.EntityFrameworkCore;

namespace Ginecologia.Modules.Auth.Infrastructure;

public sealed class AuthDbContext(DbContextOptions<AuthDbContext> options) : DbContext(options)
{
    public DbSet<AuthAccount> Accounts => Set<AuthAccount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("auth");
        var account = modelBuilder.Entity<AuthAccount>();
        account.ToTable("accounts");
        account.HasKey(x => x.Id);
        account.Property(x => x.Id).HasColumnName("id");
        account.Property(x => x.Email).HasColumnName("email").HasMaxLength(320).IsRequired();
        account.HasIndex(x => x.Email).IsUnique();
        account.Property(x => x.PasswordHash).HasColumnName("password_hash").IsRequired();
        account.Property(x => x.Role).HasColumnName("role").HasMaxLength(32).IsRequired();
        account.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
        account.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        account.Property(x => x.RecoveryAnswer1Hash).HasColumnName("recovery_answer1_hash").HasMaxLength(256);
        account.Property(x => x.RecoveryAnswer2Hash).HasColumnName("recovery_answer2_hash").HasMaxLength(256);
        account.Property(x => x.RecoveryAnswer3Hash).HasColumnName("recovery_answer3_hash").HasMaxLength(256);
        account.Property(x => x.RecoveryFailedAttempts).HasColumnName("recovery_failed_attempts").IsRequired();
        account.Property(x => x.RecoveryLockedUntilUtc).HasColumnName("recovery_locked_until_utc");
        account.Ignore(x => x.HasRecoveryAnswers);
        account.Ignore(x => x.RecoveryAnswerHashes);

    }
}
