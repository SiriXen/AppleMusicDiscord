using Microsoft.Extensions.Configuration;using AppleMusicDiscord.Artwork;using AppleMusicDiscord.Media;using AppleMusicDiscord.Models;using Microsoft.Extensions.Hosting;using Microsoft.Extensions.Logging;
namespace AppleMusicDiscord.Presence;
public sealed class PresenceWorker(IMediaSessionReader media,AppleArtworkResolver artwork,IDiscordPresencePublisher publisher,PlaybackStatusStore status,ILogger<PresenceWorker> log,IConfiguration config):BackgroundService
{
 private string? _lastIdentity;private PlaybackState _lastState=PlaybackState.Stopped;private bool _published;private DateTimeOffset _lastPublishAt=DateTimeOffset.MinValue;
 protected override async Task ExecuteAsync(CancellationToken stop)
 {
  var delay=Math.Clamp(config.GetValue("Presence:PollIntervalMilliseconds",1500),750,10000);status.SetConnection("Waiting for Apple Music");
  while(!stop.IsCancellationRequested){try{
   if(!status.Enabled){if(_published)await publisher.ClearAsync(stop);_published=false;_lastIdentity=null;status.SetTrack(TrackSnapshot.Empty);status.SetConnection("Presence paused");}
   else{
    var track=await media.ReadAsync(stop);status.SetTrack(track);
    if(!track.HasTrack||track.State==PlaybackState.Stopped){if(_published)await publisher.ClearAsync(stop);_published=false;_lastIdentity=null;_lastState=PlaybackState.Stopped;status.SetConnection("Waiting for playback");}
    else if(track.Identity!=_lastIdentity||track.State!=_lastState||!_published||DateTimeOffset.UtcNow-_lastPublishAt>=TimeSpan.FromSeconds(20)){
     var changed=track.Identity!=_lastIdentity||track.State!=_lastState||!_published;
     status.SetConnection("Connecting to Discord");
     if(changed){var resolved=await artwork.ResolveAsync(track,stop);track=track with{ArtworkUri=resolved.Artwork??track.ArtworkUri,AppleMusicUri=resolved.Track??track.AppleMusicUri};}
     await publisher.PublishAsync(track,stop);status.SetTrack(track);status.SetConnection("Connected to Discord");
     _lastIdentity=track.Identity;_lastState=track.State;_published=true;_lastPublishAt=DateTimeOffset.UtcNow;
     if(changed)log.LogInformation("Published {Title} — {Artist} ({State}).",track.Title,track.Artist,track.State);
    }
   }
  }catch(OperationCanceledException)when(stop.IsCancellationRequested){break;}catch(Exception ex){status.SetConnection("Reconnecting");log.LogWarning(ex,"Presence update failed; retrying.");_published=false;}
  await Task.Delay(delay,stop);
  }
  try{await publisher.ClearAsync(CancellationToken.None);}catch(Exception ex){log.LogDebug(ex,"Could not clear activity during shutdown.");}
 }
}