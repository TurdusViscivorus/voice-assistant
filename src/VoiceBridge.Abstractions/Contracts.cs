namespace VoiceBridge.Abstractions;

public enum TranslationLanguage { English, Georgian, Russian, German, Italian, Japanese, French, Ukrainian, Hebrew }
public enum SendMode { AutoSend, ConfirmBeforeSend }
public enum InsertionMode { UiAutomation, Clipboard }

public sealed record RecognitionResult(string Text, TimeSpan Duration);
public sealed record TranslationRequest(string Text, TranslationLanguage TargetLanguage);
public sealed record TranslationResult(string Text, string Provider, TimeSpan Duration);
public sealed record HistoryEntry(Guid Id, DateTimeOffset Timestamp, string RecognizedText, string Translation, TranslationLanguage TargetLanguage, string? ApplicationName);

public interface ISpeechProvider
{
    string Id { get; }
    Task<RecognitionResult> RecognizeAsync(Stream audio, CancellationToken cancellationToken);
}
public interface ITranslationProvider
{
    string Id { get; }
    Task<TranslationResult> TranslateAsync(TranslationRequest request, CancellationToken cancellationToken);
}
public interface ITextInserter
{
    Task InsertAsync(string text, bool sendEnter, InsertionMode mode, CancellationToken cancellationToken);
}
public interface IHistoryStore
{
    Task AddAsync(HistoryEntry entry, CancellationToken cancellationToken);
    Task<IReadOnlyList<HistoryEntry>> SearchAsync(string? query, CancellationToken cancellationToken);
}
