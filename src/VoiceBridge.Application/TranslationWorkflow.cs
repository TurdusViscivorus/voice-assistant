using VoiceBridge.Abstractions;

namespace VoiceBridge.Application;

public sealed record WorkflowOptions(TranslationLanguage DefaultLanguage, SendMode SendMode, InsertionMode InsertionMode);
public sealed record WorkflowResult(string RecognizedText, string Translation, TranslationLanguage TargetLanguage, bool RequiresConfirmation);

/// <summary>Coordinates recognition output, command parsing, translation, insertion, and privacy-safe history.</summary>
public sealed class TranslationWorkflow(ITranslationProvider translator, ITextInserter inserter, IHistoryStore history)
{
    public async Task<WorkflowResult> ProcessAsync(string transcript, WorkflowOptions options, string? applicationName, CancellationToken cancellationToken)
    {
        var parsed = TranslationCommandParser.Parse(transcript);
        if (string.IsNullOrWhiteSpace(parsed.Text)) throw new InvalidOperationException("Say a message before the translation command.");
        var language = parsed.RequestedLanguage ?? options.DefaultLanguage;
        var translated = await translator.TranslateAsync(new TranslationRequest(parsed.Text, language), cancellationToken);
        var confirmation = options.SendMode is SendMode.ConfirmBeforeSend;
        if (!confirmation)
            await inserter.InsertAsync(translated.Text, sendEnter: true, options.InsertionMode, cancellationToken);
        await history.AddAsync(new HistoryEntry(Guid.NewGuid(), DateTimeOffset.UtcNow, parsed.Text, translated.Text, language, applicationName), cancellationToken);
        return new WorkflowResult(parsed.Text, translated.Text, language, confirmation);
    }

    public Task ConfirmAndInsertAsync(string translation, InsertionMode mode, CancellationToken cancellationToken) =>
        inserter.InsertAsync(translation, sendEnter: false, mode, cancellationToken);
}
