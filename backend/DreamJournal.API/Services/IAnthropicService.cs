using DreamJournal.API.Models;

namespace DreamJournal.API.Services;

public interface IAnthropicService
{
    Task<string> AnalyzeDreamAsync(Dream dream);
}
