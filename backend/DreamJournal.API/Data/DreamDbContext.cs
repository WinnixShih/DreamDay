using DreamJournal.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DreamJournal.API.Data;

public class DreamDbContext(DbContextOptions<DreamDbContext> options) : DbContext(options)
{
    public DbSet<Dream> Dreams => Set<Dream>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Dream>()
            .Where(e => e.State == EntityState.Modified))
        {
            entry.Entity.UpdatedAt = DateTime.UtcNow;
        }
        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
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
        });
    }
}
