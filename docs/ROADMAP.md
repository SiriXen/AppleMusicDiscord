# Roadmap

## Foundation
- [x] Repository and Windows .NET project
- [x] Normalized track model and media/presence contracts
- [x] Windows CI workflow
- [x] Fix initial NuGet package downgrade
- [x] SMTC session enumeration and configurable Apple Music matching
- [x] SMTC thumbnail extraction and local caching
- [x] Apple catalogue artwork fallback
- [x] Discord desktop RPC IPC handshake and SET_ACTIVITY publisher
- [x] Listening activity, timestamps, and Apple Music button
- [ ] Verify build and runtime behavior on Windows

## Reliability
- [ ] Verify Apple Music session ID on supported app versions
- [ ] Handle session switching and multiple active media sessions
- [ ] Add robust Discord IPC reconnect loop and response/event handling
- [ ] Preserve correct timeline after pause/resume and seek
- [ ] Add structured diagnostics and log rotation

## User experience
- [ ] WPF settings window
- [ ] System tray icon and menu
- [ ] Start with Windows option
- [ ] Connection and playback status
- [ ] Artwork preview and fallback configuration

## Packaging
- [ ] Self-contained x64 publish
- [ ] Windows installer
- [ ] Versioned GitHub releases
- [ ] Upgrade/uninstall testing
