using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using AppleMusicDiscord.Models;
namespace AppleMusicDiscord.Artwork;
public sealed class AppleArtworkResolver(HttpClient http)
{
 private readonly Dictionary<string,(Uri? Artwork,Uri? Track)> _cache=new(StringComparer.OrdinalIgnoreCase);
 public async Task<(Uri? Artwork,Uri? Track)> ResolveAsync(TrackSnapshot track,CancellationToken token)
 {
  if(track.ArtworkUri is{IsAbsoluteUri:true} remote&&(remote.Scheme=="https"||remote.Scheme=="http"))return(remote,track.AppleMusicUri);
  var key=$"{track.Title}|{track.Artist}";if(_cache.TryGetValue(key,out var cached))return cached;
  if(string.IsNullOrWhiteSpace(track.Title))return(null,null);
  try
  {
   var term=Uri.EscapeDataString($"{track.Title} {track.Artist}");
   using var response=await http.GetAsync($"https://itunes.apple.com/search?term={term}&entity=song&media=music&limit=5",token);
   response.EnsureSuccessStatusCode();var data=await response.Content.ReadFromJsonAsync<SearchResponse>(cancellationToken:token);
   var item=data?.Results?.OrderByDescending(x=>string.Equals(x.ArtistName,track.Artist,StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
   Uri? art=Uri.TryCreate(item?.ArtworkUrl100?.Replace("100x100bb","600x600bb",StringComparison.OrdinalIgnoreCase),UriKind.Absolute,out var a)?a:null;
   Uri? url=Uri.TryCreate(item?.TrackViewUrl,UriKind.Absolute,out var u)?u:null;
   return _cache[key]=(art,url);
  }catch(HttpRequestException){return(null,null);}catch(System.Text.Json.JsonException){return(null,null);}
 }
 private sealed class SearchResponse{[JsonPropertyName("results")]public List<SearchResult>? Results{get;set;}}
 private sealed class SearchResult{[JsonPropertyName("artistName")]public string? ArtistName{get;set;}[JsonPropertyName("artworkUrl100")]public string? ArtworkUrl100{get;set;}[JsonPropertyName("trackViewUrl")]public string? TrackViewUrl{get;set;}}
}