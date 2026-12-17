using AppleMusicDiscord;
using AppleMusicDiscord.Models;
using Xunit;

namespace AppleMusicDiscord.Tests;

public sealed class PlaybackStatusStoreTests
{
    [Fact]
    public void DefaultsToEnabledAndEmptyTrack()
    {
        var store = new PlaybackStatusStore();

        Assert.True(store.Enabled);
        Assert.False(store.Track.HasTrack);
        Assert.Equal("Starting", store.Connection);
    }

    [Fact]
    public void StoresTrackConnectionAndEnabledState()
    {
        var store = new PlaybackStatusStore();
        var track = new TrackSnapshot(
            "Panic Switch", "Silversun Pickups", "Swoon",
            TimeSpan.FromMinutes(3), TimeSpan.FromSeconds(25),
            PlaybackState.Playing, null, null, "AppleMusic", DateTimeOffset.UtcNow);

        store.SetTrack(track);
        store.SetConnection("Connected to Discord");
        store.SetEnabled(false);

        Assert.Equal(track, store.Track);
        Assert.Equal("Connected to Discord", store.Connection);
        Assert.False(store.Enabled);
    }

    [Fact]
    public void TrackIdentityIncludesSourceApplication()
    {
        var now = DateTimeOffset.UtcNow;
        var first = new TrackSnapshot("Song", "Artist", "Album", null, null, PlaybackState.Playing, null, null, "AppleMusic", now);
        var second = first with { SourceAppUserModelId = "OtherPlayer" };

        Assert.NotEqual(first.Identity, second.Identity);
    }

    [Fact]
    public void EmptySnapshotHasNoTrack()
    {
        Assert.False(TrackSnapshot.Empty.HasTrack);
        Assert.Equal(PlaybackState.Stopped, TrackSnapshot.Empty.State);
    }
}