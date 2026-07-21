#define MyAppName "VoiceBridge AI"
#define MyAppVersion "0.1.0"
#define MyAppPublisher "VoiceBridge AI"
#define MyAppExeName "VoiceBridge.WinUI.exe"

[Setup]
AppId={{A6510D4B-157A-4E51-84D7-2D2EEFE11E2A}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\VoiceBridge AI
DefaultGroupName=VoiceBridge AI
OutputDir=..\artifacts\installer
OutputBaseFilename=VoiceBridgeAI-Setup
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.22000
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
; Signing is supplied by CI/release: SignTool=signtool sign /fd sha256 /a $f

[Files]
Source: "..\artifacts\publish\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{autoprograms}\VoiceBridge AI"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\VoiceBridge AI"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; Flags: unchecked
Name: "startup"; Description: "Start VoiceBridge AI when I sign in"; Flags: unchecked

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "VoiceBridgeAI"; ValueData: "{app}\{#MyAppExeName}"; Tasks: startup; Flags: uninsdeletevalue
