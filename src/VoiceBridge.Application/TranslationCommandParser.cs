using System.Text.RegularExpressions;
using VoiceBridge.Abstractions;

namespace VoiceBridge.Application;

public sealed record ParsedUtterance(string Text, TranslationLanguage? RequestedLanguage);

/// <summary>Extracts an optional, trailing spoken translation instruction without changing message punctuation.</summary>
public static partial class TranslationCommandParser
{
    private static readonly IReadOnlyDictionary<string, TranslationLanguage> Languages = new Dictionary<string, TranslationLanguage>(StringComparer.OrdinalIgnoreCase)
    {
        ["english"] = TranslationLanguage.English, ["georgian"] = TranslationLanguage.Georgian,
        ["russian"] = TranslationLanguage.Russian, ["german"] = TranslationLanguage.German,
        ["italian"] = TranslationLanguage.Italian, ["japanese"] = TranslationLanguage.Japanese,
        ["french"] = TranslationLanguage.French, ["ukrainian"] = TranslationLanguage.Ukrainian,
        ["hebrew"] = TranslationLanguage.Hebrew
    };

    [GeneratedRegex(@"(?:[.?!,;:\s]+)(?:(?:please\s+)?translate(?:\s+this)?\s+(?:into|to)|(?:in|to))\s+(?<language>english|georgian|russian|german|italian|japanese|french|ukrainian|hebrew)\s*[.?!]*\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex CommandRegex();

    public static ParsedUtterance Parse(string transcript)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(transcript);
        var match = CommandRegex().Match(transcript.Trim());
        if (!match.Success) return new ParsedUtterance(transcript.Trim(), null);
        var message = transcript[..match.Index].TrimEnd();
        // The separator belongs to the spoken sentence when it is terminal punctuation.
        if (match.Value.Length > 0 && match.Value[0] is '.' or '!' or '?') message += match.Value[0];
        return new ParsedUtterance(message, Languages[match.Groups["language"].Value]);
    }
}
