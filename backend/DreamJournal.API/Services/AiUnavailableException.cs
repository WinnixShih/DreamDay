namespace DreamJournal.API.Services;

/// <summary>尚未設定 AI 金鑰時，呼叫 AI 功能會拋出此例外。</summary>
public class AiUnavailableException() : Exception("AI_UNAVAILABLE");
