# Implementation notes

## Media detection
Uses Windows Global System Media Transport Controls (GSMTC/SMTC). It enumerates sessions and selects the one whose `SourceAppUserModelId` contains the configured value (default `AppleMusic`). Run `--list-sessions` if your installed Apple Music build exposes a different identifier, then configure `Media:SourceAppUserModelIdContains`.

Reads title, artist, album, playback state, timeline, source app ID, and session thumbnail. Thumbnail streams are copied into the local cache with a 12 MiB size limit.

## Discord RPC
Connects to Discord desktop IPC named pipes `discord-ipc-0` through `discord-ipc-9`, performs the RPC handshake, and sends `SET_ACTIVITY`. It publishes activity type `2` (Listening), playback timestamps, and a Play on Apple Music button. Discord desktop must be running. Only a Developer Portal Application ID is needed; never use a Discord user token.

## Artwork
Prefers the Windows SMTC thumbnail. If unavailable, queries Apple's public iTunes Search API using title and artist. The public artwork URL is passed as Rich Presence `large_image`; Discord supports external image URLs through its media proxy. If no URL is available, the app asset key `apple_music` is used.

## Diagnostics
```powershell
dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -- --list-sessions
dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -- --probe-smtc
dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj
```

## Limitations
- Apple Music's SMTC source identifier can vary by installed package/version.
- Metadata and timeline availability depend on Apple Music's implementation.
- This is a custom Rich Presence integration, not Spotify's first-party integration.
- The first version runs as a console background process; tray UI and installer remain planned.
