using Microsoft.Extensions.Configuration;
using AppleMusicDiscord.Artwork;using AppleMusicDiscord.Media;using AppleMusicDiscord.Presence;
using Microsoft.Extensions.DependencyInjection;using Microsoft.Extensions.Hosting;using Microsoft.Extensions.Logging;
using Forms=System.Windows.Forms;using Drawing=System.Drawing;
namespace AppleMusicDiscord;
public partial class App:System.Windows.Application
{
 private IHost? _host;private Forms.NotifyIcon? _tray;private MainWindow? _window;
 protected override async void OnStartup(System.Windows.StartupEventArgs e)
 {
  base.OnStartup(e);
  try{
   var settingsPath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AppleMusicDiscord","appsettings.json");
   Directory.CreateDirectory(Path.GetDirectoryName(settingsPath)!);
   if(!File.Exists(settingsPath))await File.WriteAllTextAsync(settingsPath,DefaultSettings);
   var b=Host.CreateApplicationBuilder();b.Configuration.AddJsonFile(settingsPath,optional:false,reloadOnChange:true);b.Configuration.AddEnvironmentVariables("AMDC_");b.Logging.ClearProviders();
   var appId=b.Configuration["Discord:ApplicationId"]??"";if(string.IsNullOrWhiteSpace(appId))appId=DiscordApplicationDefaults.ApplicationId;if(!string.IsNullOrWhiteSpace(appId))b.Configuration["Discord:ApplicationId"]=appId;var source=b.Configuration["Media:SourceAppUserModelIdContains"]??"AppleMusic";
   b.Services.AddSingleton<IMediaSessionReader>(_=>new SmtcMediaSessionReader(source));
   b.Services.AddHttpClient<AppleArtworkResolver>(c=>{c.DefaultRequestHeaders.UserAgent.ParseAdd("AppleMusicDiscord/0.2");c.Timeout=TimeSpan.FromSeconds(8);});
   b.Services.AddSingleton(sp=>new DiscordPresencePublisher(appId,sp.GetRequiredService<ILogger<DiscordPresencePublisher>>()));
   b.Services.AddSingleton<IDiscordPresencePublisher>(sp=>sp.GetRequiredService<DiscordPresencePublisher>());
   b.Services.AddSingleton<PlaybackStatusStore>(sp=>{var store=new PlaybackStatusStore();store.SetEnabled(b.Configuration.GetValue("Presence:Enabled",true));return store;});
   b.Services.AddHostedService<PresenceWorker>();
   _host=b.Build();await _host.StartAsync();
   _window=new MainWindow(_host.Services.GetRequiredService<PlaybackStatusStore>(),b.Configuration,settingsPath);
   _window.RequestExit+=(_,_)=>ExitApplication();SetupTray();
   if(string.IsNullOrWhiteSpace(appId)||e.Args.Any(x=>x.Equals("--window",StringComparison.OrdinalIgnoreCase)))_window.Show();else _window.Hide();
  }catch(Exception ex){System.Windows.MessageBox.Show(ex.ToString(),"Apple Music Discord — startup error",System.Windows.MessageBoxButton.OK,System.Windows.MessageBoxImage.Error);ExitApplication();}
 }
 private void SetupTray()
 {
  var menu=new Forms.ContextMenuStrip();menu.Items.Add("Open Apple Music Discord",null,(_,_)=>ShowWindow());
  menu.Items.Add("Pause / resume presence",null,(_,_)=>_window?.TogglePresenceFromTray());menu.Items.Add("About SiriXen & feature requests",null,(_,_)=>new AboutWindow().ShowDialog());menu.Items.Add("Contact developer on Discord",null,(_,_)=>System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://discord.com/users/959754333354872852"){UseShellExecute=true}));menu.Items.Add(new Forms.ToolStripSeparator());menu.Items.Add("Exit",null,(_,_)=>ExitApplication());
  _tray=new Forms.NotifyIcon{Text="Apple Music Discord",Icon=Drawing.SystemIcons.Application,ContextMenuStrip=menu,Visible=true};_tray.DoubleClick+=(_,_)=>ShowWindow();
  _tray.ShowBalloonTip(3500,"Apple Music Discord","Running in the background. Discord activity updates when Apple Music plays.",Forms.ToolTipIcon.Info);
 }
 private void ShowWindow(){if(_window is null)return;_window.Show();_window.WindowState=System.Windows.WindowState.Normal;_window.Activate();}
 private void ExitApplication(){if(_tray is not null){_tray.Visible=false;_tray.Dispose();_tray=null;}Shutdown();}
 protected override async void OnExit(System.Windows.ExitEventArgs e){if(_host is not null){try{await _host.StopAsync(TimeSpan.FromSeconds(3));}catch{} _host.Dispose();}base.OnExit(e);}
 private const string DefaultSettings="""{"Discord":{"ApplicationId":""},"Media":{"SourceAppUserModelIdContains":"AppleMusic"},"Presence":{"PollIntervalMilliseconds":1500,"Enabled":true},"App":{"StartWithWindows":false}}""";
}