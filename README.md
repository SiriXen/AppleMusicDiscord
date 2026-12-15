# AppleMusicDiscord

A lightweight Windows companion that publishes the currently playing Apple Music track to Discord as Rich Presence.

> **Status:** Early development. The repository currently contains the project foundation and build pipeline. Playback detection and Discord publishing must be validated on a Windows machine with Apple Music and Discord installed.

## Goals

- Detect the active Windows media session through System Media Transport Controls (SMTC).
- Read track title, artist, album, playback state, and timeline.
- Publish a listening activity to the Discord desktop client through Discord Rich Presence.
- Resolve album artwork and display it in the activity where Discord's asset rules permit.
- Run quietly in the Windows notification area and reconnect after Discord restarts.

## Planned architecture

```text
Apple Music (Windows)
        |
        v
Windows SMTC adapter
        |
        v
Normalized track snapshot
        |
        +------> Artwork resolver
        |
        v
Presence coordinator
        |
        v
Discord RPC client
        |
        v
Discord Rich Presence
```

## Requirements

- Windows 10 or Windows 11 (x64)
- .NET 8 SDK
- Apple Music for Windows
- Discord desktop application

## Build

```powershell
dotnet restore .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj
dotnet build .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -c Release
```

## Configuration

Create a local `appsettings.json` from `appsettings.example.json` and set your Discord Application ID. Do not commit personal tokens, credentials, or machine-specific configuration.

The Discord Application ID is a public application identifier, not a user token. Create an application in the [Discord Developer Portal](https://discord.com/developers/applications).

## Important implementation notes

- SMTC reports media sessions exposed by Windows; Apple Music's exact metadata and timeline behavior must be verified against the installed app version.
- Rich Presence is not Spotify's official first-party integration. It is a custom Discord application activity.
- Artwork behavior depends on Discord's Rich Presence image rules. Remote artwork URLs are not assumed to work as arbitrary large-image keys; the implementation will use supported image assets/URLs only after validation.
- No Apple Music account credentials are required or collected.

## Development status

See [ROADMAP.md](docs/ROADMAP.md) for milestones and known limitations.

## License

MIT. See [LICENSE](LICENSE).
