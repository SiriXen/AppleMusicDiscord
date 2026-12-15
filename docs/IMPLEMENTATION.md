# Implementation notes

## Media detection

The current reader uses Windows Global System Media Transport Controls (GSMTC/SMTC). It requests the session manager, reads the current session, media properties, playback information, and timeline.

### Known limitations in the initial reader

- `GetCurrentSession()` returns the Windows-selected current session, which must be checked against Apple Music behavior on the target machine.
- A media session may exist while no meaningful track is active.
- Timeline values can be unavailable or stale for some apps.
- Thumbnail is a stream reference, not a public URL. A later implementation must copy the stream to a cache file or resolve catalogue artwork separately.
- The current code reads a snapshot on demand. Event-driven session and playback notifications are planned to reduce polling and improve responsiveness.

## Discord transport

The publisher is currently an explicit placeholder. No fake success is reported. The next implementation step is to select a maintained .NET Discord RPC library, verify its current API, pin its package version, and test against Discord desktop on Windows.

Rich Presence is an activity registered by a Discord application. It is not the same as the official Spotify integration and cannot reproduce Spotify's first-party badge or controls exactly.

## Artwork

SMTC thumbnail data and Apple catalogue artwork are separate sources. Prefer the session thumbnail when available; otherwise resolve a catalogue match using track title and artist, with caching and fallback behavior. Do not assume any arbitrary remote image URL is accepted by the Discord RPC image field.

## Diagnostics

Run:

```powershell
dotnet run --project .\src\AppleMusicDiscord.App\AppleMusicDiscord.App.csproj -- --probe-smtc
```

The output reports the selected Windows media session's title, artist, album, state, and timeline if exposed.
