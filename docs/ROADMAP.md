# Roadmap

## Phase 0 — Repository foundation
- [x] Create repository and project structure
- [x] Add Windows-targeted .NET project
- [x] Define normalized track model and media/presence contracts
- [x] Add CI build workflow
- [ ] Verify restore/build on Windows runner

## Phase 1 — Apple Music detection
- [x] Add initial SMTC reader
- [ ] Verify Apple Music session selection behavior
- [ ] Verify metadata updates between tracks
- [ ] Verify pause, resume, and stopped behavior
- [ ] Retrieve thumbnail stream into a local image file
- [ ] Track timeline position reliably

## Phase 2 — Discord Rich Presence
- [ ] Select and pin a maintained Discord RPC client
- [ ] Connect to Discord desktop IPC
- [ ] Publish track title, artist, and album
- [ ] Publish timestamps for elapsed playback
- [ ] Clear activity when playback stops or session disappears
- [ ] Reconnect after Discord restarts

## Phase 3 — Artwork
- [ ] Resolve Apple catalogue artwork from metadata
- [ ] Validate Discord image asset/URL support
- [ ] Add artwork caching and fallback image
- [ ] Avoid unnecessary network requests

## Phase 4 — User experience
- [ ] WPF settings window
- [ ] System tray icon and menu
- [ ] Start with Windows option
- [ ] Connection and playback status
- [ ] Logging and diagnostics

## Phase 5 — Packaging
- [ ] Self-contained x64 publish
- [ ] Installer
- [ ] Versioning and release workflow
- [ ] Upgrade/uninstall testing

## Acceptance criteria
- Playing a track in Apple Music results in a matching Discord activity.
- Track changes update without restarting the app.
- Pause/resume does not reset the track identity.
- Playback stop clears the activity.
- Discord restart causes automatic reconnection.
- No Apple Music account credentials are requested or stored.
