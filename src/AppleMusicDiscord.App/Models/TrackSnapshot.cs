namespace AppleMusicDiscord.Models;

public sealed record TrackSnapshot(
    string Title,
    string Artist,
    string Album,
    TimeSpan? Duration,
    TimeSpan? Position,
    PlaybackState State,
    Uri? ArtworkUri,
    DateTimeOffset ObservedAt)
{
    public bool HasTrack => !string.IsNullOrWhiteSpace(Title);

    public static TrackSnapshot Empty { get; } = new(
        string.Empty,
        string.Empty,
        string.Empty,
        null,
        null,
        PlaybackState.Stopped,
        null,
        DateTimeOffset.UtcNow);
}

public enum PlaybackState
{
    Stopped,
    Paused,
    Playing
}
