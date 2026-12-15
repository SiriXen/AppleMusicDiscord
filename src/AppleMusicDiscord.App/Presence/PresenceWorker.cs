using Microsoft.Extensions.Configuration;
using AppleMusicDiscord.Artwork;using AppleMusicDiscord.Media;using AppleMusicDiscord.Models;using Microsoft.Extensions.Hosting;using Microsoft.Extensions.Logging;
namespace AppleMusicDiscord.Presence;
public sealed class PresenceWorker(IMediaSessionReader media,AppleArtworkResolver artwork,IDiscordPresencePublisher publisher,ILogger<PresenceWorker> log,IConfiguration config):BackgroundService
{
 private string? _lastIdentity;private PlaybackState _lastState=PlaybackState.Stopped;private bool _published;
 protected override async Task ExecuteAsync(CancellationToken stop)
 {
  var delay=Math.Clamp(config.GetValue("Presence:PollIntervalMilliseconds",1500),750,10000);log.LogInformation("Monitoring Apple Music SMTC session.");
  while(!stop.IsCancellationRequested){try{
   var track=await media.ReadAsync(stop);
   if(!track.HasTrack||track.State==PlaybackState.Stopped){if(_published){await publisher.ClearAsync(stop);log.LogInformation("Playback stopped; cleared Discord activity.");}_published=false;_lastIdentity=null;_lastState=PlaybackState.Stopped;}
   else if(track.Identity!=_lastIdentity||track.State!=_lastState||!_published){
    var resolved=await artwork.ResolveAsync(track,stop);track=track with{ArtworkUri=resolved.Artwork??track.ArtworkUri,AppleMusicUri=resolved.Track??track.AppleMusicUri};
    await publisher.PublishAsync(track,stop);_lastIdentity=track.Identity;_lastState=track.State;_published=true;
    log.LogInformation("Published {Title} — {Artist} ({State}).",track.Title,track.Artist,track.State);
   }
  }catch(OperationCanceledException)when(stop.IsCancellationRequested){break;}catch(Exception ex){log.LogWarning(ex,"Presence update failed; retrying.");_published=false;}
  await Task.Delay(delay,stop);
  }
  try{await publisher.ClearAsync(CancellationToken.None);}catch(Exception ex){log.LogDebug(ex,"Could not clear activity during shutdown.");}
 }
}