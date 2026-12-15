using Microsoft.Extensions.Configuration;
using AppleMusicDiscord.Artwork;using AppleMusicDiscord.Media;using AppleMusicDiscord.Presence;using Microsoft.Extensions.DependencyInjection;using Microsoft.Extensions.Hosting;using Microsoft.Extensions.Logging;
namespace AppleMusicDiscord;
internal static class Program
{
 private static async Task<int> Main(string[] args){try{
  var b=Host.CreateApplicationBuilder(args);b.Configuration.AddJsonFile("appsettings.json",optional:true,reloadOnChange:true);b.Configuration.AddEnvironmentVariables("AMDC_");
  b.Logging.ClearProviders();b.Logging.AddSimpleConsole(o=>{o.SingleLine=true;o.TimestampFormat="HH:mm:ss ";});
  var appId=b.Configuration["Discord:ApplicationId"]??"";var source=b.Configuration["Media:SourceAppUserModelIdContains"]??"AppleMusic";
  b.Services.AddSingleton<IMediaSessionReader>(_=>new SmtcMediaSessionReader(source));
  b.Services.AddHttpClient<AppleArtworkResolver>(c=>{c.DefaultRequestHeaders.UserAgent.ParseAdd("AppleMusicDiscord/0.2");c.Timeout=TimeSpan.FromSeconds(8);});
  b.Services.AddSingleton(sp=>new DiscordPresencePublisher(appId,sp.GetRequiredService<ILogger<DiscordPresencePublisher>>()));
  b.Services.AddSingleton<IDiscordPresencePublisher>(sp=>sp.GetRequiredService<DiscordPresencePublisher>());
  b.Services.AddHostedService<PresenceWorker>();
  if(args.Contains("--list-sessions",StringComparer.OrdinalIgnoreCase)){foreach(var id in await new SmtcMediaSessionReader(source).ListSessionsAsync(CancellationToken.None))Console.WriteLine(id);return 0;}
  if(args.Contains("--probe-smtc",StringComparer.OrdinalIgnoreCase)){var t=await new SmtcMediaSessionReader(source).ReadAsync(CancellationToken.None);Console.WriteLine($"Source: {t.SourceAppUserModelId}\nState: {t.State}\nTitle: {t.Title}\nArtist: {t.Artist}\nAlbum: {t.Album}\nPosition: {t.Position} / {t.Duration}\nArtwork: {t.ArtworkUri}");return 0;}
  using var host=b.Build();await host.RunAsync();return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}