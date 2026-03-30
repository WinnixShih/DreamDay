using DreamJournal.API.Data;
using DreamJournal.API.DTOs;
using DreamJournal.API.Models;
using DreamJournal.API.Services;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace DreamJournal.Tests.Services;

public class DreamServiceTests
{
    private static DreamDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DreamDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new DreamDbContext(options);
    }

    private static DreamService CreateService(DreamDbContext db)
    {
        var anthropic = Substitute.For<IAnthropicService>();
        return new DreamService(db, anthropic);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllDreams_OrderedByDreamDateDesc()
    {
        // Arrange
        using var db = CreateDbContext();
        db.Dreams.AddRange(
            new Dream { Title = "Older Dream", Content = "...", DreamDate = new DateOnly(2024, 1, 1), Emotion = DreamEmotion.Happy, DreamType = DreamType.Normal },
            new Dream { Title = "Newer Dream", Content = "...", DreamDate = new DateOnly(2024, 6, 15), Emotion = DreamEmotion.Peaceful, DreamType = DreamType.Normal }
        );
        await db.SaveChangesAsync();
        var service = CreateService(db);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Newer Dream", result[0].Title);
        Assert.Equal("Older Dream", result[1].Title);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsDream()
    {
        // Arrange
        using var db = CreateDbContext();
        var dream = new Dream { Title = "Test Dream", Content = "Dream content", DreamDate = new DateOnly(2024, 3, 10), Emotion = DreamEmotion.Excited, DreamType = DreamType.LucidDream };
        db.Dreams.Add(dream);
        await db.SaveChangesAsync();
        var service = CreateService(db);

        // Act
        var result = await service.GetByIdAsync(dream.ShortId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dream.ShortId, result.Id);
        Assert.Equal("Test Dream", result.Title);
        Assert.Equal("Dream content", result.Content);
        Assert.Equal(DreamEmotion.Excited, result.Emotion);
        Assert.Equal(DreamType.LucidDream, result.DreamType);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);

        // Act
        var result = await service.GetByIdAsync("nonexist");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesDreamWithNanoId()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);
        var request = new CreateDreamRequest
        {
            Title = "New Dream",
            Content = "A wonderful dream",
            DreamDate = new DateOnly(2024, 5, 20),
            Emotion = DreamEmotion.Happy,
            DreamType = DreamType.Normal
        };

        // Act
        var result = await service.CreateAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Id);
        // NanoID should not be a GUID format
        Assert.False(Guid.TryParse(result.Id, out _), "ID should be NanoID, not GUID");
        Assert.Equal("New Dream", result.Title);
        Assert.Equal("A wonderful dream", result.Content);
        Assert.Equal(new DateOnly(2024, 5, 20), result.DreamDate);

        // Verify it's persisted
        var fetched = await service.GetByIdAsync(result.Id);
        Assert.NotNull(fetched);
        Assert.Equal("New Dream", fetched.Title);
    }

    [Fact]
    public async Task UpdateAsync_ExistingId_UpdatesDream()
    {
        // Arrange
        using var db = CreateDbContext();
        var dream = new Dream { Title = "Original Title", Content = "Original Content", DreamDate = new DateOnly(2024, 1, 1), Emotion = DreamEmotion.Neutral, DreamType = DreamType.Normal };
        db.Dreams.Add(dream);
        await db.SaveChangesAsync();
        var service = CreateService(db);

        var updateRequest = new UpdateDreamRequest
        {
            Title = "Updated Title",
            Content = "Updated Content",
            DreamDate = new DateOnly(2024, 2, 2),
            Emotion = DreamEmotion.Anxious,
            DreamType = DreamType.Nightmare
        };

        // Act
        var result = await service.UpdateAsync(dream.ShortId, updateRequest);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Title", result.Title);
        Assert.Equal("Updated Content", result.Content);
        Assert.Equal(new DateOnly(2024, 2, 2), result.DreamDate);
        Assert.Equal(DreamEmotion.Anxious, result.Emotion);
        Assert.Equal(DreamType.Nightmare, result.DreamType);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);
        var request = new UpdateDreamRequest
        {
            Title = "Title",
            Content = "Content",
            DreamDate = new DateOnly(2024, 1, 1),
            Emotion = DreamEmotion.Neutral,
            DreamType = DreamType.Normal
        };

        // Act
        var result = await service.UpdateAsync("doesnotexist", request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ExistingId_ReturnsTrueAndRemovesDream()
    {
        // Arrange
        using var db = CreateDbContext();
        var dream = new Dream { Title = "To Delete", Content = "Content", DreamDate = new DateOnly(2024, 1, 1), Emotion = DreamEmotion.Neutral, DreamType = DreamType.Normal };
        db.Dreams.Add(dream);
        await db.SaveChangesAsync();
        var service = CreateService(db);

        // Act
        var deleted = await service.DeleteAsync(dream.ShortId);

        // Assert
        Assert.True(deleted);
        var fetched = await service.GetByIdAsync(dream.ShortId);
        Assert.Null(fetched);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingId_ReturnsFalse()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);

        // Act
        var result = await service.DeleteAsync("doesnotexist");

        // Assert
        Assert.False(result);
    }
}
