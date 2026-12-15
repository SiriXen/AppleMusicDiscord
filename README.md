# AppleMusicDiscord

A lightweight Windows companion that publishes the currently playing Apple Music track to Discord as Rich Presence.

**Status:** Early development. This branch adds SMTC session detection, thumbnail caching, Apple catalogue artwork fallback, and a native Discord desktop RPC IPC publisher. Windows runtime validation is still required.

## Features
- Selects the Apple Music media session using its Windows SMTC source app ID.
- Reads title, artist, album, playback state, and timeline.
- Saves the SMTC album thumbnail to a local cache.
- Looks up Apple catalogue artwork when the session thumbnail is unavailable.
- Connects to Discord desktop through its local RPC named pipe.
- Publishes a Listening activity, playback timestamps, and a Play on Apple Music button.
- Clears activity when playback stops.

## Requirements
- Windows 10 (19041+) or Windows 11, x64
- .NET 8 SDK
- Apple Music for Windows
- Discord desktop application

## Setup
1. Create an application at https://discord.com/developers/applications.
2. Copy its Application ID.
3. Copy `appsettings.example.json` to `appsettings.json`.
4. Put the ID in `Discord:ApplicationId`.
5. Start Discord desktop and Apple Music.
6. Run:
```powershell
dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj
```

Do not use or share a Discord account token. Only the Application ID is needed.

## Diagnostics
```powershell
dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -- --list-sessions
dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -- --probe-smtc
```
If the Apple Music session ID is not matched, configure `Media:SourceAppUserModelIdContains` using a unique substring printed by `--list-sessions`.

## Build
```powershell
dotnet restore .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj
dotnet build .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -c Release
```
This is a custom Discord Rich Presence application, not Spotify's first-party integration. Runtime behavior must be tested with the installed Apple Music and Discord versions. See [ROADMAP.md](docs/ROADMAP.md).
