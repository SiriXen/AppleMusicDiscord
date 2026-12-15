namespace AppleMusicDiscord.Models;
public sealed record TrackSnapshot(string Title,string Artist,string Album,TimeSpan? Duration,TimeSpan? Position,PlaybackState State,Uri? ArtworkUri,Uri? AppleMusicUri,string SourceAppUserModelId,DateTimeOffset ObservedAt)
{
 public bool HasTrack=>!string.IsNullOrWhiteSpace(Title);
 public string Identity=>$"{Title}\u001f{Artist}\u001f{Album}\u001f{SourceAppUserModelId}";
 public static TrackSnapshot Empty{get;}=new(string.Empty,string.Empty,string.Empty,null,null,PlaybackState.Stopped,null,null,string.Empty,DateTimeOffset.UtcNow);
}
public enum PlaybackState{Stopped,Paused,Playing}