# Implementation notes

## Media detection
Uses Windows Global System Media Transport Controls (GSMTC). It enumerates sessions and selects the first session whose `SourceAppUserModelId` contains the configured value (default `AppleMusic`). Run `--list-sessions` if your installed Apple Music build exposes a different identifier, then configure `Media:SourceAppUserModelIdContains`.

Reads title, artist, album, playback state, timeline, source app ID, and session thumbnail. Thumbnail streams are copied into the local cache with a 12 MiB size limit.

## Discord RPC
Connects to Discord desktop IPC named pipes `discord-ipc-0` through `discord-ipc-9`, performs the RPC handshake, and sends `SET_ACTIVITY`. It publishes activity type `2` (Listening), playback timestamps, and a Play on Apple Music button. Discord desktop must be running. Only a Developer Portal Application ID is needed; never use a Discord user token.

## Artwork
Prefers the Windows SMTC thumbnail. If unavailable, queries Apple's public iTunes Search API using title and artist. If no artwork URL is available, the app asset key `apple_music` is used.

## Desktop experience
The WPF dashboard provides now-playing information, presence controls, settings, and a scrollable content area. The app uses a branded Windows icon for the executable, window, system tray and installer. Closing the window hides it to the tray; use the tray Exit command to stop the background service.

## Diagnostics
```powershell
dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -- --list-sessions
dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -- --probe-smtc
dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj
```

## Known limitations and release checks
- Apple Music's SMTC source identifier can vary by installed package/version.
- Metadata and timeline availability depend on Apple Music's implementation.
- Discord desktop must be running for local RPC.
- The Rich Presence integration is custom and is not Spotify's first-party integration.
- Verify Discord reconnect after restarts, pause/seek/track switching, missing metadata, and multiple Windows configurations.
- The current build pipeline compiles and packages the app; it does not replace real Windows integration testing.
