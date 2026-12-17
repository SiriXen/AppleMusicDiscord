; Apple Music Discord installer — Inno Setup 6
#define AppName "Apple Music Discord"
#define AppVersion "0.3.1"
#define AppPublisher "SiriXen"
#define AppExe "AppleMusicDiscord.exe"
[Setup]
AppId={{F2E23C41-7E35-4D3B-A5A6-5B2E3C47B912}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\Apple Music Discord
DefaultGroupName={#AppName}
UninstallDisplayIcon={app}\{#AppExe}
SetupIconFile=..\src\AppleMusicDiscord.App\Assets\apple-music-discord.ico
OutputDir=..\artifacts
OutputBaseFilename=AppleMusicDiscord-Setup-{#AppVersion}-x64
ArchitecturesInstallIn64BitMode=x64
ArchitecturesAllowed=x64
PrivilegesRequired=lowest
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
[Tasks]
Name: "startup"; Description: "Start Apple Music Discord when I sign in"; GroupDescription: "Additional options:"; Flags: unchecked
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional options:"
[Files]
Source: "..\artifacts\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{group}\Apple Music Discord"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\Apple Music Discord"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon
[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "AppleMusicDiscord"; ValueData: """{app}\{#AppExe}"" --minimized"; Tasks: startup; Flags: uninsdeletevalue
[Run]
Filename: "{app}\{#AppExe}"; Description: "Launch Apple Music Discord"; Flags: postinstall nowait skipifsilent
