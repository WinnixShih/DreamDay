using DreamJournal.API.Data;
using DreamJournal.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Pgvector;

namespace DreamJournal.Tests;

public static class TestDatabase
{
    /// <summary>
    /// 使用 InMemory 資料庫，並讓它能儲存 pgvector 的 Vector 欄位（InMemory provider 不支援此型別）。
    /// </summary>
    public static DbContextOptionsBuilder UseTestDatabase(this DbContextOptionsBuilder options, string name) =>
        options
            .UseInMemoryDatabase(name)
            .ReplaceService<IModelCustomizer, VectorAsStringModelCustomizer>();

    public static DreamDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<DreamDbContext>();
        options.UseTestDatabase(Guid.NewGuid().ToString());
        return new DreamDbContext(options.Options);
    }

    private sealed class VectorAsStringModelCustomizer(ModelCustomizerDependencies dependencies)
        : ModelCustomizer(dependencies)
    {
        public override void Customize(ModelBuilder modelBuilder, DbContext context)
        {
            base.Customize(modelBuilder, context);

            modelBuilder.Entity<Dream>()
                .Property(d => d.Embedding)
                .HasConversion(v => v!.ToString(), s => new Vector(s));
        }
    }
}
