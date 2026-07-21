# Install VoiceBridge AI on Windows 11

> **Current project status:** the installer and WinUI shell are present, but speech capture, AI-provider adapters, hotkeys, text insertion, automatic updates, and settings persistence have not yet been implemented. Installing this build lets you validate the application shell; it does not yet provide end-to-end voice translation.

## Option A — Install a release build (recommended)

Use this option when a maintainer has published a signed installer.

1. Open the repository's **Releases** page in GitHub.
2. Download `VoiceBridgeAI-Setup.exe` from the latest release assets. Do not download source-code ZIP files.
3. In File Explorer, right-click the downloaded file, select **Properties**, and confirm the expected publisher appears on the **Digital Signatures** tab. If there is no expected signature, stop and obtain the installer from the release owner.
4. Double-click `VoiceBridgeAI-Setup.exe`.
5. If Windows displays a User Account Control prompt, verify the publisher and select **Yes**.
6. Keep the default installation folder, select **Next**, then **Install**.
7. Optionally select **Create a desktop shortcut** and **Start VoiceBridge AI when I sign in**.
8. Select **Finish**. VoiceBridge AI is available from the Start menu.

### Uninstall

Open **Settings → Apps → Installed apps → VoiceBridge AI → Uninstall**, then follow the prompts. The application history is stored in your user profile and should be removed separately only if a future release documents its exact location.

## Option B — Build and install from source

Use this option for developers or when no release installer is available.

### 1. Prepare Windows

1. Use **Windows 11 x64** (build 22000 or later).
2. Install the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0).
3. Install [Visual Studio 2022](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload. This provides the Windows App SDK/WinUI build tools.
4. Install [Inno Setup 6](https://jrsoftware.org/isdl.php). Ensure its compiler executable (`iscc.exe`) is available on your `PATH`.
5. Install Git, then open PowerShell.

### 2. Get and validate the source

```powershell
git clone https://github.com/<OWNER>/voice-assistant.git
cd voice-assistant
dotnet restore VoiceBridge.sln
dotnet build VoiceBridge.sln --configuration Release --no-restore
dotnet test tests/VoiceBridge.Application.Tests/VoiceBridge.Application.Tests.csproj --configuration Release --no-build
```

All commands must finish without errors before packaging.

### 3. Create the installer

```powershell
pwsh -ExecutionPolicy Bypass -File .\scripts\package.ps1
```

The script publishes a self-contained 64-bit application and generates:

```text
artifacts\installer\VoiceBridgeAI-Setup.exe
```

Run that file and follow the same steps in **Option A**. The self-contained installer bundles the .NET runtime, so end users do not need to install .NET or Python.

## First launch

1. Open **VoiceBridge AI** from the Start menu.
2. Confirm that the shell opens and select the microphone and default target language.
3. Do not expect the **Start recording** button or `Ctrl + Alt + Space` to perform voice translation in the current foundation build. Those integrations must be added before production deployment.

## Troubleshooting

| Problem | What to do |
| --- | --- |
| `iscc` is not recognized | Reinstall Inno Setup and add its installation directory to `PATH`, then open a new PowerShell window. |
| `dotnet` is not recognized | Install the .NET 9 SDK, not only the runtime, then open a new PowerShell window. |
| Build fails on WinUI/Windows App SDK dependencies | Update Visual Studio 2022 and ensure the .NET desktop development workload is installed. |
| Windows blocks the installer | Verify the file came from the release owner and that its signing certificate is expected. Do not bypass Windows warnings for an untrusted file. |
