# Apple Music Discord

A lightweight Windows background companion that automatically shares Apple Music playback to Discord Rich Presence. It is **not a music player**.

## Creator & contact

Created and developed by **SiriXen**. In the app, click the creator name or **Contact developer on Discord** to open the creator's Discord profile: https://discord.com/users/959754333354872852.

## How it works
1. Install and launch Apple Music Discord once.
2. On first launch, enter your Discord Application ID (from the Discord Developer Portal) and save.
3. Keep Discord desktop and Apple Music running.
4. After setup, Apple Music Discord starts quietly in the system tray. Open Apple Music and play music; your Discord activity updates automatically.

The companion reads Windows media-session metadata (SMTC), resolves album artwork, and publishes the activity through Discord's local RPC connection. It does not need to stay visibly open.

## Features
- Automatic Apple Music session detection and track-change updates.
- Album artwork from SMTC, with Apple catalogue fallback.
- Discord Rich Presence with listening activity, playback timestamps and Apple Music link.
- Lightweight system-tray background operation.
- Tray controls to open settings, pause/resume presence, or exit.
- Optional Windows sign-in startup.
- Self-contained Windows x64 installer.

## Requirements
Windows 10 (19041+) or Windows 11 x64, Apple Music for Windows, and Discord desktop.

## Configuration
Create an application in the Discord Developer Portal and copy its Application ID into the app's settings. Only the Application ID is needed. Never use or share a Discord user token.

Settings are stored in `%LOCALAPPDATA%\AppleMusicDiscord\appsettings.json`. After setup, the app starts in the tray by default. Double-click the tray icon to open settings; use `--window` to force the window to open.

## Diagnostics
In a development checkout:
- `dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -- --list-sessions`
- `dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -- --probe-smtc`

If Apple Music is not detected, set the session match field to a substring of its SMTC source app ID.
