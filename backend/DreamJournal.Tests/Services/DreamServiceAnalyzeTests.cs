using DreamJournal.API.Data;
using DreamJournal.API.Models;
using DreamJournal.API.Services;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace DreamJournal.Tests.Services;

public class DreamServiceAnalyzeTests
{
    private const string TestUserShortId = "testUsr1";

    private static (DreamDbContext db, IAnthropicService anthropic, DreamService service) CreateSetup()
    {
        var options = new DbContextOptionsBuilder<DreamDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new DreamDbContext(options);
        var anthropic = Substitute.For<IAnthropicService>();
        var service = new DreamService(db, anthropic);
        return (db, anthropic, service);
    }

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
    public async Task AnalyzeAsync_ExistingDream_CallsAnthropicAndSavesResult()
    {
        // Arrange
        var (db, anthropic, service) = CreateSetup();
        var user = await SeedUserAsync(db);
        var dream = new Dream
        {
            Title = "Flying Dream",
            Content = "I was flying over the mountains",
            DreamDate = new DateOnly(2024, 4, 10),
            Emotion = DreamEmotion.Excited,
            DreamType = DreamType.LucidDream,
            UserId = user.Id
        };
        db.Dreams.Add(dream);
        await db.SaveChangesAsync();

        var expectedAnalysis = "This dream represents freedom and transcendence.";
        anthropic.AnalyzeDreamAsync(Arg.Any<Dream>()).Returns(expectedAnalysis);

        // Act
        var result = await service.AnalyzeAsync(dream.ShortId, TestUserShortId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedAnalysis, result.Analysis);

        // Verify IAnthropicService was called exactly once
        await anthropic.Received(1).AnalyzeDreamAsync(Arg.Any<Dream>());

        // Verify analysis was persisted to DB
        var persisted = await db.Dreams.FirstOrDefaultAsync(d => d.ShortId == dream.ShortId);
        Assert.Equal(expectedAnalysis, persisted!.Analysis);
    }

    [Fact]
    public async Task AnalyzeAsync_NonExistingDream_ReturnsNullAndDoesNotCallAnthropic()
    {
        // Arrange
        var (db, anthropic, service) = CreateSetup();

        // Act
        var result = await service.AnalyzeAsync("nonexistentid", TestUserShortId);

        // Assert
        Assert.Null(result);
        await anthropic.DidNotReceive().AnalyzeDreamAsync(Arg.Any<Dream>());
    }

    [Fact]
    public async Task ShareDreamAsync_NewPublicDream_GeneratesTagsAndSetsIsPublicTrue()
    {
        // Arrange
        var (db, anthropic, service) = CreateSetup();
        var user = await SeedUserAsync(db);
        var dream = new Dream
        {
            Title = "Ocean Dream",
            Content = "Swimming in a vast ocean",
            DreamDate = new DateOnly(2024, 5, 1),
            Emotion = DreamEmotion.Peaceful,
            DreamType = DreamType.Normal,
            IsPublic = false,
            UserId = user.Id
        };
        db.Dreams.Add(dream);
        await db.SaveChangesAsync();

        var generatedTags = new[] { "ocean", "water", "peaceful" };
        anthropic.GenerateTagsAsync(Arg.Any<string>(), Arg.Any<string>()).Returns(generatedTags);

        // Act
        var result = await service.ShareDreamAsync(dream.ShortId, TestUserShortId);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsPublic);
        Assert.Equal(generatedTags, result.Tags);

        await anthropic.Received(1).GenerateTagsAsync(dream.Title, dream.Content);
    }

    [Fact]
    public async Task ShareDreamAsync_AlreadyPublicDream_TogglesIsPublicToFalse()
    {
        // Arrange
        var (db, anthropic, service) = CreateSetup();
        var user = await SeedUserAsync(db);
        var dream = new Dream
        {
            Title = "Already Public Dream",
            Content = "This dream is already public",
            DreamDate = new DateOnly(2024, 5, 15),
            Emotion = DreamEmotion.Happy,
            DreamType = DreamType.Normal,
            IsPublic = true,
            Tags = new[] { "existing", "tags" },
            UserId = user.Id
        };
        db.Dreams.Add(dream);
        await db.SaveChangesAsync();

        // Act
        var result = await service.ShareDreamAsync(dream.ShortId, TestUserShortId);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.IsPublic);

        // Tags should be preserved
        Assert.Equal(new[] { "existing", "tags" }, result.Tags);

        // GenerateTags should NOT have been called
        await anthropic.DidNotReceive().GenerateTagsAsync(Arg.Any<string>(), Arg.Any<string>());
    }
}
