using Xunit;
using VoiceBridge.Abstractions;
using VoiceBridge.Application;
namespace VoiceBridge.Application.Tests;
public sealed class TranslationCommandParserTests
{
    [Theory]
    [InlineData("Hello team. Translate into Georgian.", "Hello team.", TranslationLanguage.Georgian)]
    [InlineData("Good morning everyone, please translate into German", "Good morning everyone", TranslationLanguage.German)]
    [InlineData("Ship this update in French", "Ship this update", TranslationLanguage.French)]
    public void Parse_extracts_a_trailing_command(string input, string text, TranslationLanguage language)
    { var result = TranslationCommandParser.Parse(input); Assert.Equal(text, result.Text); Assert.Equal(language, result.RequestedLanguage); }
    [Fact]
    public void Parse_preserves_message_without_command()
    { var result = TranslationCommandParser.Parse("No command here."); Assert.Equal("No command here.", result.Text); Assert.Null(result.RequestedLanguage); }
}
