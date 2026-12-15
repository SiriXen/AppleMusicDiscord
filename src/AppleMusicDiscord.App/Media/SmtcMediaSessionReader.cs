using AppleMusicDiscord.Models;
using Windows.Media.Control;

namespace AppleMusicDiscord.Media;

/// <summary>
/// Reads the current Windows Global System Media Transport Controls session.
/// Runtime behavior must be validated on Windows with Apple Music installed.
/// </summary>
public sealed class SmtcMediaSessionReader : IMediaSessionReader
{
    public async Task<TrackSnapshot> ReadAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var manager = await GlobalSystemMediaTransportControlsSessionManager
            .RequestAsync()
            .AsTask(cancellationToken);

        var session = manager.GetCurrentSession();
        if (session is null)
            return TrackSnapshot.Empty;

        var properties = await session.TryGetMediaPropertiesAsync()
            .AsTask(cancellationToken);

        var playback = session.GetPlaybackInfo();
        var timeline = session.GetTimelineProperties();

        var state = playback.PlaybackStatus switch
        {
            GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing => PlaybackState.Playing,
            GlobalSystemMediaTransportControlsSessionPlaybackStatus.Paused => PlaybackState.Paused,
            _ => PlaybackState.Stopped
        };

        var duration = timeline.EndTime - timeline.StartTime;
        var position = timeline.Position - timeline.StartTime;

        Uri? artworkUri = null;
        if (properties.Thumbnail is not null)
        {
            // Thumbnail stream retrieval is intentionally implemented in a later phase.
            // Do not assume the SMTC thumbnail has a public URL.
        }

        return new TrackSnapshot(
            properties.Title ?? string.Empty,
            properties.Artist ?? string.Empty,
            properties.AlbumTitle ?? string.Empty,
            duration > TimeSpan.Zero ? duration : null,
            position >= TimeSpan.Zero ? position : null,
            state,
            artworkUri,
            DateTimeOffset.UtcNow);
    }
}
