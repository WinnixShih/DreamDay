using DreamJournal.API.Data;
using DreamJournal.API.DTOs;
using DreamJournal.API.Models;
using DreamJournal.API.Services;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace DreamJournal.Tests.Services;

public class DreamServiceTests
{
    private const string TestUserShortId = "testUsr1";

    private static DreamDbContext CreateDbContext()
    {
        return TestDatabase.CreateContext();
    }

    private static DreamService CreateService(DreamDbContext db)
    {
        var ai = Substitute.For<IAiService>();
        var cache = new Microsoft.Extensions.Caching.Memory.MemoryCache(
            new Microsoft.Extensions.Caching.Memory.MemoryCacheOptions());
        return new DreamService(db, ai, cache);
    }

    /// <summary>Add a test user and return the User entity.</summary>
    private static async Task<User> SeedUserAsync(DreamDbContext db)
    {
        var user = new User
        {
            ShortId = TestUserShortId,
            Email = "test@example.com",
            PasswordHash = "hash"
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllDreams_OrderedByDreamDateDesc()
    {
        // Arrange
        using var db = CreateDbContext();
        var user = await SeedUserAsync(db);
        db.Dreams.AddRange(
            new Dream { Title = "Older Dream", Content = "...", DreamDate = new DateOnly(2024, 1, 1), Emotion = DreamEmotion.Happy, DreamType = DreamType.Normal, UserId = user.Id },
            new Dream { Title = "Newer Dream", Content = "...", DreamDate = new DateOnly(2024, 6, 15), Emotion = DreamEmotion.Peaceful, DreamType = DreamType.Normal, UserId = user.Id }
        );
        await db.SaveChangesAsync();
        var service = CreateService(db);

        // Act
        var result = await service.GetAllAsync(TestUserShortId);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Newer Dream", result[0].Title);
        Assert.Equal("Older Dream", result[1].Title);
    }

    [Fact]
    public async Task GetAllAsync_OnlyReturnsOwnDreams()
    {
        // Arrange
        using var db = CreateDbContext();
        var user = await SeedUserAsync(db);

        // Another user's dream
        var otherUser = new User { ShortId = "otherUsr2", Email = "other@example.com", PasswordHash = "hash" };
        db.Users.Add(otherUser);
        await db.SaveChangesAsync();

        db.Dreams.AddRange(
            new Dream { Title = "My Dream", Content = "...", DreamDate = new DateOnly(2024, 1, 1), Emotion = DreamEmotion.Happy, DreamType = DreamType.Normal, UserId = user.Id },
            new Dream { Title = "Other Dream", Content = "...", DreamDate = new DateOnly(2024, 1, 2), Emotion = DreamEmotion.Happy, DreamType = DreamType.Normal, UserId = otherUser.Id }
        );
        await db.SaveChangesAsync();
        var service = CreateService(db);

        // Act
        var result = await service.GetAllAsync(TestUserShortId);

        // Assert
        Assert.Single(result);
        Assert.Equal("My Dream", result[0].Title);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsDream()
    {
        // Arrange
        using var db = CreateDbContext();
        var user = await SeedUserAsync(db);
        var dream = new Dream { Title = "Test Dream", Content = "Dream content", DreamDate = new DateOnly(2024, 3, 10), Emotion = DreamEmotion.Excited, DreamType = DreamType.LucidDream, UserId = user.Id };
        db.Dreams.Add(dream);
        await db.SaveChangesAsync();
        var service = CreateService(db);

        // Act
        var result = await service.GetByIdAsync(dream.ShortId, TestUserShortId);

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
        var result = await service.GetByIdAsync("nonexist", TestUserShortId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_OtherOwner_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        using var db = CreateDbContext();
        var user = await SeedUserAsync(db);
        var dream = new Dream { Title = "Test Dream", Content = "...", DreamDate = new DateOnly(2024, 3, 10), Emotion = DreamEmotion.Happy, DreamType = DreamType.Normal, UserId = user.Id };
        db.Dreams.Add(dream);
        await db.SaveChangesAsync();
        var service = CreateService(db);

        // Act & Assert: different user tries to access → 403
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.GetByIdAsync(dream.ShortId, "wrongUser1"));
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesDreamWithNanoId()
    {
        // Arrange
        using var db = CreateDbContext();
        var user = await SeedUserAsync(db);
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
        var result = await service.CreateAsync(request, TestUserShortId);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Id);
        // NanoID should not be a GUID format
        Assert.False(Guid.TryParse(result.Id, out _), "ID should be NanoID, not GUID");
        Assert.Equal("New Dream", result.Title);
        Assert.Equal("A wonderful dream", result.Content);
        Assert.Equal(new DateOnly(2024, 5, 20), result.DreamDate);

        // Verify it's persisted — use the same userId
        var fetched = await service.GetByIdAsync(result.Id, TestUserShortId);
        Assert.NotNull(fetched);
        Assert.Equal("New Dream", fetched.Title);
    }

    [Fact]
    public async Task UpdateAsync_ExistingId_UpdatesDream()
    {
        // Arrange
        using var db = CreateDbContext();
        var user = await SeedUserAsync(db);
        var dream = new Dream { Title = "Original Title", Content = "Original Content", DreamDate = new DateOnly(2024, 1, 1), Emotion = DreamEmotion.Neutral, DreamType = DreamType.Normal, UserId = user.Id };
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
        var result = await service.UpdateAsync(dream.ShortId, updateRequest, TestUserShortId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Title", result.Title);
        Assert.Equal("Updated Content", result.Content);
        Assert.Equal(new DateOnly(2024, 2, 2), result.DreamDate);
        Assert.Equal(DreamEmotion.Anxious, result.Emotion);
        Assert.Equal(DreamType.Nightmare, result.DreamType);
    }

    [Fact]
    public async Task CreateAsync_InvalidUserId_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        using var db = CreateDbContext();
        // Note: no user seeded in DB
        var service = CreateService(db);
        var request = new CreateDreamRequest
        {
            Title = "Ghost Dream",
            Content = "...",
            DreamDate = new DateOnly(2024, 1, 1),
            Emotion = DreamEmotion.Neutral,
            DreamType = DreamType.Normal
        };

        // Act & Assert: userId that doesn't exist in DB → 403
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.CreateAsync(request, "nonexistentUserId"));
    }

    [Fact]
    public async Task UpdateAsync_OtherOwner_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        using var db = CreateDbContext();
        var user = await SeedUserAsync(db);
        var dream = new Dream { Title = "My Dream", Content = "...", DreamDate = new DateOnly(2024, 1, 1), Emotion = DreamEmotion.Neutral, DreamType = DreamType.Normal, UserId = user.Id };
        db.Dreams.Add(dream);
        await db.SaveChangesAsync();
        var service = CreateService(db);
        var request = new UpdateDreamRequest
        {
            Title = "Hacked Title",
            Content = "Hacked Content",
            DreamDate = new DateOnly(2024, 1, 1),
            Emotion = DreamEmotion.Neutral,
            DreamType = DreamType.Normal
        };

        // Act & Assert: wrong user tries to update → 403
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.UpdateAsync(dream.ShortId, request, "wrongUser1"));
    }

    [Fact]
    public async Task DeleteAsync_OtherOwner_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        using var db = CreateDbContext();
        var user = await SeedUserAsync(db);
        var dream = new Dream { Title = "My Dream", Content = "...", DreamDate = new DateOnly(2024, 1, 1), Emotion = DreamEmotion.Neutral, DreamType = DreamType.Normal, UserId = user.Id };
        db.Dreams.Add(dream);
        await db.SaveChangesAsync();
        var service = CreateService(db);

        // Act & Assert: wrong user tries to delete → 403
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.DeleteAsync(dream.ShortId, "wrongUser1"));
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
        var result = await service.UpdateAsync("doesnotexist", request, TestUserShortId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ExistingId_ReturnsTrueAndRemovesDream()
    {
        // Arrange
        using var db = CreateDbContext();
        var user = await SeedUserAsync(db);
        var dream = new Dream { Title = "To Delete", Content = "Content", DreamDate = new DateOnly(2024, 1, 1), Emotion = DreamEmotion.Neutral, DreamType = DreamType.Normal, UserId = user.Id };
        db.Dreams.Add(dream);
        await db.SaveChangesAsync();
        var service = CreateService(db);

        // Act
        var deleted = await service.DeleteAsync(dream.ShortId, TestUserShortId);

        // Assert
        Assert.True(deleted);
        var fetched = await service.GetByIdAsync(dream.ShortId, TestUserShortId);
        Assert.Null(fetched);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingId_ReturnsFalse()
    {
        // Arrange
        using var db = CreateDbContext();
        var service = CreateService(db);

        // Act
        var result = await service.DeleteAsync("doesnotexist", TestUserShortId);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task Embedding_RoundTripsThroughDatabase()
    {
        using var db = CreateDbContext();
        var dream = new Dream { Title = "t", Content = "c", Embedding = new Pgvector.Vector(new[] { 0.5f, -1.25f, 2f }) };
        db.Dreams.Add(dream);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var saved = await db.Dreams.SingleAsync(d => d.Id == dream.Id);

        Assert.Equal(new[] { 0.5f, -1.25f, 2f }, saved.Embedding!.ToArray());
    }
}
