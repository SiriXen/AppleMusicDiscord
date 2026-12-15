using AppleMusicDiscord.Models;
using Windows.Media.Control;
using Windows.Storage.Streams;
namespace AppleMusicDiscord.Media;
public sealed class SmtcMediaSessionReader:IMediaSessionReader
{
 private readonly string _sourceMatch;
 private readonly string _cacheDirectory=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AppleMusicDiscord","cache");
 public SmtcMediaSessionReader(string sourceMatch="AppleMusic")=>_sourceMatch=sourceMatch;
 public async Task<IReadOnlyList<string>> ListSessionsAsync(CancellationToken token)
 {
  var manager=await GlobalSystemMediaTransportControlsSessionManager.RequestAsync().AsTask(token);
  return manager.GetSessions().Select(s=>s.SourceAppUserModelId).ToArray();
 }
 public async Task<TrackSnapshot> ReadAsync(CancellationToken token)
 {
  token.ThrowIfCancellationRequested();
  var manager=await GlobalSystemMediaTransportControlsSessionManager.RequestAsync().AsTask(token);
  var session=manager.GetSessions().FirstOrDefault(s=>s.SourceAppUserModelId.Contains(_sourceMatch,StringComparison.OrdinalIgnoreCase));
  if(session is null)return TrackSnapshot.Empty;
  var p=await session.TryGetMediaPropertiesAsync().AsTask(token);
  var playback=session.GetPlaybackInfo();var timeline=session.GetTimelineProperties();
  var state=playback.PlaybackStatus switch{GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing=>PlaybackState.Playing,GlobalSystemMediaTransportControlsSessionPlaybackStatus.Paused=>PlaybackState.Paused,_=>PlaybackState.Stopped};
  var duration=timeline.EndTime-timeline.StartTime;var position=timeline.Position-timeline.StartTime;
  Uri? artwork=null;
  if(p.Thumbnail is not null){try{artwork=await SaveThumbnailAsync(p.Thumbnail,token);}catch{/* Optional artwork. */}}
  return new TrackSnapshot(p.Title??"",p.Artist??"",p.AlbumTitle??"",duration>TimeSpan.Zero?duration:null,position>=TimeSpan.Zero?position:null,state,artwork,null,session.SourceAppUserModelId,DateTimeOffset.UtcNow);
 }
 private async Task<Uri?> SaveThumbnailAsync(IRandomAccessStreamReference thumbnail,CancellationToken token)
 {
  using var stream=await thumbnail.OpenReadAsync().AsTask(token);
  if(stream.Size<=0||stream.Size>12*1024*1024)return null;
  using var reader=new DataReader(stream.GetInputStreamAt(0));await reader.LoadAsync((uint)stream.Size).AsTask(token);
  var bytes=new byte[(int)stream.Size];reader.ReadBytes(bytes);Directory.CreateDirectory(_cacheDirectory);
  var ext=stream.ContentType.ToLowerInvariant() switch{"image/png"=>".png","image/webp"=>".webp","image/gif"=>".gif",_=>".jpg"};
  var path=Path.Combine(_cacheDirectory,Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes))+ext);
  if(!File.Exists(path))await File.WriteAllBytesAsync(path,bytes,token);return new Uri(path);
 }
}