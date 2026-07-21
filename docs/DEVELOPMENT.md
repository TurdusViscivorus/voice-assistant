# Development guide

The solution follows presentation, application, abstractions, and infrastructure boundaries. Provider implementations depend on `ISpeechProvider` and `ITranslationProvider`; the workflow never depends on a specific cloud or local model. Add provider configuration through the WinUI composition root, preserve cancellation tokens, and never log raw audio or API keys. Run `dotnet test` before submitting changes.
