# VoiceBridge AI

A Windows 11 voice-to-translation companion: hold the global hotkey, speak an English message and a trailing instruction such as “translate into Georgian,” then insert the result into the focused app.

> **Status:** This repository is a secure, testable foundation. The WinUI shell and application workflow are implemented; production speech capture, global hotkey registration, provider adapters, UI Automation insertion, credential storage, and updater integration are explicit extension points rather than misleading placeholder functionality.

## Design

- **Windows-native shell:** WinUI 3, Mica-aware Fluent layout, accessible controls, and an Azure Blue recording affordance.
- **Clean boundaries:** contracts isolate speech, translation, insertion, and history. Add OpenAI/Azure/OpenAI-compatible local adapters without coupling them to UI or workflow logic.
- **Privacy:** history persists recognized/translated text only. Audio is never stored by the included data layer.
- **Sending:** the workflow supports immediate insertion or a confirmation path, plus UI Automation or clipboard insertion modes.
- **Commands:** accepts trailing `Translate into…`, `Please translate into…`, `Translate this into…`, `In…`, and `To…` commands for all requested output languages.

## Solution layout

| Project | Responsibility |
| --- | --- |
| `VoiceBridge.Abstractions` | Provider and persistence contracts, shared models |
| `VoiceBridge.Application` | Command parsing and async translation workflow |
| `VoiceBridge.Infrastructure` | SQLite history implementation |
| `VoiceBridge.WinUI` | Windows 11 presentation shell |
| `VoiceBridge.Application.Tests` | Parser behavior tests |

## Build and package (Windows)

1. Install the .NET 9 SDK and Inno Setup 6.
2. Run `dotnet test VoiceBridge.sln`.
3. Run `pwsh ./scripts/package.ps1` to self-contained publish for `win-x64` and create `artifacts/installer/VoiceBridgeAI-Setup.exe`.

The installer creates a Start menu entry, provides optional desktop and startup tasks, includes uninstall support, and accepts release-pipeline signing through Inno Setup's `SignTool` directive.

## Provider implementation notes

Register a concrete `ISpeechProvider` (Whisper, Faster Whisper, or whisper.cpp), `ITranslationProvider` (OpenAI, Azure OpenAI, Gemini, Claude, Ollama, LM Studio, or another local model), and `ITextInserter` (UI Automation with clipboard fallback) in the Windows composition root. Keep provider secrets in Windows Credential Manager/DPAPI, pass cancellation tokens end-to-end, and record only sanitized operational metrics.

See the [step-by-step Windows installation guide](docs/INSTALLATION.md), [development guidance](docs/DEVELOPMENT.md), and the [administrator guide](docs/ADMINISTRATOR.md).
