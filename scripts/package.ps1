$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
  dotnet publish src/VoiceBridge.WinUI/VoiceBridge.WinUI.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o artifacts/publish
  & iscc installer/VoiceBridge.iss
} finally { Pop-Location }
