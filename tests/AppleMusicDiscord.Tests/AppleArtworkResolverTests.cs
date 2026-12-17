using System.Net;
using System.Text;
using AppleMusicDiscord.Artwork;
using AppleMusicDiscord.Models;
using Xunit;

namespace AppleMusicDiscord.Tests;

public sealed class AppleArtworkResolverTests
{
    [Fact]
    public async Task PrefersExactTrackAndArtistAndCachesLookup()
    {
        const string payload = """
        {
          "results": [
            {
              "trackName": "Panic Switch (Live)",
              "artistName": "Silversun Pickups",
              "collectionName": "Live",
              "artworkUrl100": "https://example.com/live/100x100bb.jpg",
              "trackViewUrl": "https://music.apple.com/us/album/live/1"
            },
            {
              "trackName": "Panic Switch",
              "artistName": "Silversun Pickups",
              "collectionName": "Swoon",
              "artworkUrl100": "https://example.com/swoon/100x100bb.jpg",
              "trackViewUrl": "https://music.apple.com/us/album/swoon/2"
            }
          ]
        }
        """;
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        });
        using var client = new HttpClient(handler);
        var resolver = new AppleArtworkResolver(client);
        var track = new TrackSnapshot(
            "Panic Switch", "Silversun Pickups", "Swoon",
            TimeSpan.FromMinutes(3), TimeSpan.Zero, PlaybackState.Playing,
            null, null, "AppleMusic", DateTimeOffset.UtcNow);

        var first = await resolver.ResolveAsync(track, CancellationToken.None);
        var second = await resolver.ResolveAsync(track, CancellationToken.None);

        Assert.Equal("https://example.com/swoon/600x600bb.jpg", first.Artwork?.AbsoluteUri);
        Assert.Equal("https://music.apple.com/us/album/swoon/2", first.Track?.AbsoluteUri);
        Assert.Equal(first, second);
        Assert.Equal(1, handler.RequestCount);
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestCount++;
            return Task.FromResult(responseFactory(request));
        }
    }
}