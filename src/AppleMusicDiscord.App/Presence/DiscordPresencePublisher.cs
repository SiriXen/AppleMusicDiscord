using System.IO;
using System.IO.Pipes;using System.Text.Json;using AppleMusicDiscord.Models;using Microsoft.Extensions.Logging;
namespace AppleMusicDiscord.Presence;
public sealed class DiscordPresencePublisher:IDiscordPresencePublisher
{
 private readonly string _applicationId;private readonly ILogger<DiscordPresencePublisher> _logger;private NamedPipeClientStream? _pipe;private readonly SemaphoreSlim _gate=new(1,1);
 public DiscordPresencePublisher(string applicationId,ILogger<DiscordPresencePublisher> logger){_applicationId=applicationId;_logger=logger;}
 public async Task ConnectAsync(CancellationToken token)
 {
  if(_pipe?.IsConnected==true)return;
  if(string.IsNullOrWhiteSpace(_applicationId)||_applicationId=="REPLACE_WITH_YOUR_DISCORD_APPLICATION_ID")throw new InvalidOperationException("Set Discord:ApplicationId in appsettings.json.");
  await _gate.WaitAsync(token);try
  {
   if(_pipe?.IsConnected==true)return;await DisposePipeAsync();Exception? last=null;
   for(var i=0;i<10;i++){var candidate=new NamedPipeClientStream(".", $"discord-ipc-{i}",PipeDirection.InOut,PipeOptions.Asynchronous);
    try{await candidate.ConnectAsync(700,token);_pipe=candidate;await WriteFrameAsync(0,JsonSerializer.SerializeToUtf8Bytes(new{v=1,client_id=_applicationId}),token);
     using var timeout=CancellationTokenSource.CreateLinkedTokenSource(token);timeout.CancelAfter(TimeSpan.FromSeconds(3));var ready=await ReadFrameAsync(timeout.Token);
     if(ready.Opcode!=1)throw new IOException("Unexpected Discord RPC handshake opcode.");_logger.LogInformation("Connected to Discord IPC pipe {Pipe}.",i);return;
    }catch(Exception ex) when(ex is IOException or TimeoutException or OperationCanceledException){last=ex;await candidate.DisposeAsync();_pipe=null;if(ex is OperationCanceledException&&token.IsCancellationRequested)throw;}
   }throw new IOException("Discord desktop IPC not found. Start Discord desktop.",last);
  }finally{_gate.Release();}
 }
 public async Task PublishAsync(TrackSnapshot track,CancellationToken token)
 {
  if(!track.HasTrack){await ClearAsync(token);return;}await ConnectAsync(token);
  var activity=new Dictionary<string,object?>{{"type",2},{"details",Limit(track.Title,128)},{"state",Limit(string.IsNullOrWhiteSpace(track.Artist)?track.Album:track.Artist,128)},{"assets",BuildAssets(track)}};
  if(track.State==PlaybackState.Playing&&track.Duration is{} d&&track.Position is{} p&&d>p){var now=DateTimeOffset.UtcNow;activity["timestamps"]=new{start=(now-p).ToUnixTimeMilliseconds(),end=(now+d-p).ToUnixTimeMilliseconds()};}
  var play=track.AppleMusicUri??new Uri("https://music.apple.com/search?term="+Uri.EscapeDataString($"{track.Title} {track.Artist}"));
  activity["buttons"]=new[]{new{label="Play on Apple Music",url=play.ToString()}};
  await WriteFrameAsync(1,JsonSerializer.SerializeToUtf8Bytes(new{cmd="SET_ACTIVITY",args=new{pid=Environment.ProcessId,activity},nonce=Guid.NewGuid().ToString("N")}),token);
 }
 public async Task ClearAsync(CancellationToken token){if(_pipe?.IsConnected!=true)return;await WriteFrameAsync(1,JsonSerializer.SerializeToUtf8Bytes(new{cmd="SET_ACTIVITY",args=new{pid=Environment.ProcessId,activity=(object?)null},nonce=Guid.NewGuid().ToString("N")}),token);}
 private static object BuildAssets(TrackSnapshot t){var a=new Dictionary<string,string>();if(t.ArtworkUri is{IsAbsoluteUri:true} art&&(art.Scheme=="https"||art.Scheme=="http")){a["large_image"]=art.ToString();a["large_text"]=Limit(string.IsNullOrWhiteSpace(t.Album)?"Apple Music":t.Album,128);}else{a["large_image"]="apple_music";a["large_text"]="Apple Music";}return a;}
 private async Task WriteFrameAsync(int op,byte[] data,CancellationToken token){var p=_pipe;if(p?.IsConnected!=true)throw new IOException("Discord IPC closed.");var h=new byte[8];BitConverter.GetBytes(op).CopyTo(h,0);BitConverter.GetBytes(data.Length).CopyTo(h,4);await p.WriteAsync(h,token);await p.WriteAsync(data,token);await p.FlushAsync(token);}
 private async Task<(int Opcode,byte[] Payload)> ReadFrameAsync(CancellationToken token){var p=_pipe??throw new IOException("IPC disconnected.");var h=new byte[8];await ReadExactlyAsync(p,h,token);var op=BitConverter.ToInt32(h,0);var len=BitConverter.ToInt32(h,4);if(len<0||len>1048576)throw new IOException("Invalid RPC frame.");var data=new byte[len];await ReadExactlyAsync(p,data,token);return(op,data);}
 private static async Task ReadExactlyAsync(Stream s,byte[] b,CancellationToken t){var o=0;while(o<b.Length){var n=await s.ReadAsync(b.AsMemory(o),t);if(n==0)throw new EndOfStreamException("Discord closed IPC.");o+=n;}}
 private async Task DisposePipeAsync(){if(_pipe is not null){await _pipe.DisposeAsync();_pipe=null;}}
 private static string Limit(string s,int n)=>s.Length<=n?s:s[..n];
 public async ValueTask DisposeAsync(){await DisposePipeAsync();_gate.Dispose();}
}