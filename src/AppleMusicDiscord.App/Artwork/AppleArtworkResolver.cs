using System.Net.Http.Json;
using System.Text.Json.Serialization;
using AppleMusicDiscord.Models;

namespace AppleMusicDiscord.Artwork;

public sealed class AppleArtworkResolver(HttpClient http)
{
    private const int MaxCacheEntries = 128;
    private readonly Dictionary<string, (Uri? Artwork, Uri? Track)> _cache = new(StringComparer.OrdinalIgnoreCase);
    private readonly Queue<string> _cacheOrder = new();

    public async Task<(Uri? Artwork, Uri? Track)> ResolveAsync(TrackSnapshot track, CancellationToken token)
    {
        if (track.ArtworkUri is { IsAbsoluteUri: true } remote && (remote.Scheme == "https" || remote.Scheme == "http"))
            return (remote, track.AppleMusicUri);

        var key = $"{track.Title}|{track.Artist}|{track.Album}";
        if (_cache.TryGetValue(key, out var cached)) return cached;
        if (string.IsNullOrWhiteSpace(track.Title)) return (null, null);

        try
        {
            var term = Uri.EscapeDataString($"{track.Title} {track.Artist}");
            using var response = await http.GetAsync($"https://itunes.apple.com/search?term={term}&entity=song&media=music&limit=8", token);
            response.EnsureSuccessStatusCode();
            var data = await response.Content.ReadFromJsonAsync<SearchResponse>(cancellationToken: token);
            var item = data?.Results?
                .OrderByDescending(x => Score(x, track))
                .FirstOrDefault();

            Uri? art = Uri.TryCreate(item?.ArtworkUrl100?.Replace("100x100bb", "600x600bb", StringComparison.OrdinalIgnoreCase), UriKind.Absolute, out var a) ? a : null;
            Uri? url = Uri.TryCreate(item?.TrackViewUrl, UriKind.Absolute, out var u) ? u : null;
            var result = (art, url);
            Remember(key, result);
            return result;
        }
        catch (HttpRequestException) { return (null, null); }
        catch (System.Text.Json.JsonException) { return (null, null); }
    }

    private static int Score(SearchResult result, TrackSnapshot track)
    {
        var score = 0;
        if (string.Equals(result.TrackName, track.Title, StringComparison.OrdinalIgnoreCase)) score += 4;
        if (string.Equals(result.ArtistName, track.Artist, StringComparison.OrdinalIgnoreCase)) score += 4;
        if (!string.IsNullOrWhiteSpace(track.Album) && string.Equals(result.CollectionName, track.Album, StringComparison.OrdinalIgnoreCase)) score += 2;
        return score;
    }

    private void Remember(string key, (Uri? Artwork, Uri? Track) value)
    {
        if (_cache.ContainsKey(key)) return;
        while (_cache.Count >= MaxCacheEntries && _cacheOrder.TryDequeue(out var oldest))
            _cache.Remove(oldest);
        _cache[key] = value;
        _cacheOrder.Enqueue(key);
    }

    private sealed class SearchResponse
    {
        [JsonPropertyName("results")]
        public List<SearchResult>? Results { get; set; }
    }

    private sealed class SearchResult
    {
        [JsonPropertyName("artistName")] public string? ArtistName { get; set; }
        [JsonPropertyName("trackName")] public string? TrackName { get; set; }
        [JsonPropertyName("collectionName")] public string? CollectionName { get; set; }
        [JsonPropertyName("artworkUrl100")] public string? ArtworkUrl100 { get; set; }
        [JsonPropertyName("trackViewUrl")] public string? TrackViewUrl { get; set; }
    }
}