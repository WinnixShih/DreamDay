namespace DreamJournal.API.DTOs;

public record DreamStatsEntry(string Date, double EmotionValue, string Emotion);

public record DreamStatsResponse(List<DreamStatsEntry> Entries);
