# Apple Music Discord

A Windows companion that publishes Apple Music playback as Discord Rich Presence.

## Current build — 0.2.0
- Windows SMTC session detection and track metadata.
- Album artwork from SMTC, with Apple catalogue fallback.
- Discord desktop RPC using its local IPC connection.
- Listening activity, playback timestamps and Apple Music link.
- WPF dashboard with now-playing artwork and connection status.
- System tray operation; closing the window hides the app.
- Pause/resume presence control.
- Settings for Discord Application ID, media session match and polling interval.
- Optional Windows sign-in startup.
- Self-contained Windows x64 publish and Inno Setup installer.

## Requirements
Windows 10 (19041+) or Windows 11 x64, Apple Music for Windows, and Discord desktop.

## First launch
1. Start Discord desktop and Apple Music.
2. Launch Apple Music Discord.
3. Open Settings and enter the Application ID from the Discord Developer Portal.
4. Save and restart the app.
5. Play a track. The dashboard and Discord profile should update.

Only a Discord Application ID is required. Never use or share a Discord user token.

## Diagnostics
In a development checkout, use the diagnostic switches:
- `dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -- --list-sessions`
- `dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -- --probe-smtc`

If Apple Music is not detected, set the session match field to a substring of its SMTC source app ID.

Settings are stored in %LOCALAPPDATA%\AppleMusicDiscord\appsettings.json.
