# Roadmap

## Foundation
- [x] Windows .NET app and SMTC reader
- [x] Apple artwork fallback
- [x] Discord desktop RPC publisher
- [x] Listening activity, timestamps and Apple Music link
- [x] Windows x64 self-contained CI build

## Desktop experience
- [x] Branded app, taskbar, tray and installer icon (uploaded image is used only as the icon)
- [x] iOS-inspired dark dashboard and About window
- [x] Scrollable dashboard/settings
- [x] Presence enable/disable control
- [x] Album-art URI caching in the UI to prevent repeated reload flicker
- [x] Live playback progress refresh
- [x] Single-instance guard
- [x] Diagnostic log folder access from tray and About
- [x] Optional Windows sign-in startup
- [ ] Responsive narrow-window layout verification

## Reliability and release
- [x] Automatic Discord IPC reconnect retry loop
- [x] Daily file logging for connection and playback failures
- [ ] Verify SMTC source IDs across Apple Music versions
- [ ] Verify pause, seek, track switching and missing metadata
- [ ] Verify Discord reconnect after Discord restarts
- [x] Add automated unit tests for playback state and track identity\n- [ ] Add broader integration tests
- [ ] Test Windows installer on clean Windows 10 and 11 machines
- [x] Add a manual GitHub Releases update check\n- [ ] Publish first stable GitHub Release\n- [ ] Sign installer and configure a signed release/update channel
