using DreamJournal.API.Models;
using Microsoft.EntityFrameworkCore;
using Pgvector.EntityFrameworkCore;

namespace DreamJournal.API.Data;

public class DreamDbContext(DbContextOptions<DreamDbContext> options) : DbContext(options)
{
    public DbSet<Dream> Dreams => Set<Dream>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<DreamResonance> DreamResonances => Set<DreamResonance>();
    public DbSet<Comment> Comments => Set<Comment>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Dream>()
            .Where(e => e.State == EntityState.Modified))
        {
            entry.Entity.UpdatedAt = DateTime.UtcNow;
        }

        foreach (var entry in ChangeTracker.Entries<User>()
            .Where(e => e.State == EntityState.Modified))
        {
            entry.Entity.UpdatedAt = DateTime.UtcNow;
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasPostgresExtension("vector");

        builder.Entity<Dream>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.ShortId).IsRequired().HasMaxLength(8);
            e.HasIndex(x => x.ShortId).IsUnique();
            e.Property(x => x.Title).IsRequired().HasMaxLength(200);
            e.Property(x => x.Content).IsRequired();
            e.Property(x => x.DreamDate).IsRequired();
            e.Property(x => x.Emotion).HasConversion<int>();
            e.Property(x => x.DreamType).HasConversion<int>();
            e.Property(x => x.CreatedAt).HasColumnType("timestamp with time zone");
            e.Property(x => x.UpdatedAt).HasColumnType("timestamp with time zone");
            e.Property(x => x.Tags)
                .HasColumnType("text[]")
                .HasDefaultValueSql("'{}'");
            e.Property(x => x.ResonanceCount).HasDefaultValue(0);
            e.Property(x => x.IsPublic).HasDefaultValue(false);

            e.Property(x => x.Embedding)
                .HasColumnType("vector(768)")
                .IsRequired(false);

            // FK to User (nullable, ON DELETE SET NULL)
            e.Property(x => x.UserId).IsRequired(false);
            e.HasOne(x => x.User)
                .WithMany(u => u.Dreams)
                .HasForeignKey(x => x.UserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<User>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.ShortId).IsRequired().HasMaxLength(21);
            e.HasIndex(x => x.ShortId).IsUnique();
            e.Property(x => x.Email).IsRequired().HasMaxLength(320);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.PasswordHash).IsRequired();
            e.Property(x => x.CreatedAt).HasColumnType("timestamp with time zone");
            e.Property(x => x.UpdatedAt).HasColumnType("timestamp with time zone");
        });

        builder.Entity<RefreshToken>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Token).IsRequired();
            e.HasIndex(x => x.Token).IsUnique();
            e.Property(x => x.ExpiresAt).HasColumnType("timestamp with time zone");
            e.Property(x => x.RevokedAt).HasColumnType("timestamp with time zone").IsRequired(false);
            e.Property(x => x.CreatedAt).HasColumnType("timestamp with time zone");

            // FK to User
            e.HasOne(x => x.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(x => x.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<DreamResonance>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UserId).IsRequired().HasMaxLength(21);
            e.Property(x => x.DreamShortId).IsRequired().HasMaxLength(8);
            e.HasIndex(x => new { x.UserId, x.DreamShortId }).IsUnique();
            e.Property(x => x.CreatedAt).HasColumnType("timestamp with time zone");
        });

        builder.Entity<Comment>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.DreamShortId).IsRequired().HasMaxLength(8);
            e.HasIndex(x => x.DreamShortId);
            e.Property(x => x.UserId).IsRequired().HasMaxLength(21);
            e.Property(x => x.UserDisplayName).IsRequired().HasMaxLength(100);
            e.Property(x => x.Content).IsRequired().HasMaxLength(500);
            e.Property(x => x.CreatedAt).HasColumnType("timestamp with time zone");
        });
    }
}
