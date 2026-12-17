# Apple Music Discord

A lightweight Windows background companion that automatically shares Apple Music playback to Discord Rich Presence. It is **not a music player**.

## About the creator & feedback
Created and developed by **SiriXen**.
- Discord: https://discord.com/users/959754333354872852
- Feature requests and bug reports: https://github.com/SiriXen/AppleMusicDiscord/issues/new

Please do not send passwords, Discord tokens, or other sensitive account details.

## How it works
1. Install and launch Apple Music Discord once.
2. Official release installers are preconfigured; local developer builds may need a Discord Application ID.
3. Keep Discord desktop and Apple Music running.
4. Apple Music Discord detects playback and publishes Rich Presence. The window can stay hidden in the system tray.

## Features
- Apple Music Windows media-session detection.
- Album artwork from SMTC, with Apple catalogue fallback and local caching.
- Discord listening activity, timestamps and Apple Music link.
- System tray controls, single-instance protection and optional Windows sign-in startup.
- In-app presence toggle and settings.
- Daily diagnostic log files.\n- Manual GitHub Releases update check (opens the official release page; it does not silently download or install updates).
- Self-contained Windows x64 installer.

## Requirements
Windows 10 (19041+) or Windows 11 x64, Apple Music for Windows, and Discord desktop.

## Configuration
Settings are stored in `%LOCALAPPDATA%\AppleMusicDiscord\appsettings.json`.
- `Discord:ApplicationId`: local developer builds only; official release builds are preconfigured.
- `Media:SourceAppUserModelIdContains`: substring used to identify the Apple Music SMTC session.
- `Presence:PollIntervalMilliseconds`: polling interval, 750–10000 ms.
- `Presence:Enabled`: enables/disables Discord activity.
- `App:StartWithWindows`: Windows sign-in startup.

Changes to source matching and polling require an app restart. Presence can be paused immediately from the dashboard or tray.

## Diagnostics
Use **About & feedback → Open diagnostic logs**, or open:
`%LOCALAPPDATA%\AppleMusicDiscord\logs`

The app writes daily files named `app-yyyy-MM-dd.log`. Logs include startup, Discord IPC connection attempts, track publication, and recoverable failures. They do not contain Discord user tokens.

If Apple Music is not detected, set the session match field to a substring of its SMTC source app ID. Keep Discord desktop running; the companion retries the local IPC connection automatically.

## Updates
Open **About & feedback → Check for updates** to compare the installed version with the latest stable GitHub Release. If an update is available, the app opens the official release page for review. Updates are not installed automatically. A public GitHub Release must exist for this check to find a newer version.
