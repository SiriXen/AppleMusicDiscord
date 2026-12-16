# Apple Music Discord

A lightweight Windows background companion that automatically shares Apple Music playback to Discord Rich Presence. It is **not a music player**.

## About the creator & feedback

Created and developed by **SiriXen**, an independent developer. Apple Music Discord was built to bring Apple Music listening activity to Discord in a simple, quiet way.

Have a feature idea, improvement request, or bug report? Open **About & feedback** in the app or use the links below:
- Discord: https://discord.com/users/959754333354872852
- Feature requests and bug reports: https://github.com/SiriXen/AppleMusicDiscord/issues/new

Please do not send passwords, Discord tokens, or other sensitive account details.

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

**Official SiriXen release installers** are preconfigured with the Apple Music Discord application ID. Users do not need to create their own Discord Developer application or enter an ID. They only need the Discord desktop client running and signed in.

For local developer builds, configure `Discord:ApplicationId` in `%LOCALAPPDATA%\AppleMusicDiscord\appsettings.json`, or supply the MSBuild property `DiscordApplicationId` at publish time. The public source repository intentionally does not contain the developer application ID.

Settings are stored in `%LOCALAPPDATA%\AppleMusicDiscord\appsettings.json`. After setup, the app starts in the tray by default. Double-click the tray icon to open settings; use `--window` to force the window to open.

The official GitHub Actions build reads the repository Actions secret named `DISCORD_APPLICATION_ID`. Repository maintainers must add this secret under **Settings → Secrets and variables → Actions** before producing a public preconfigured installer.

## Diagnostics
In a development checkout:
- `dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -- --list-sessions`
- `dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -- --probe-smtc`

If Apple Music is not detected, set the session match field to a substring of its SMTC source app ID.
