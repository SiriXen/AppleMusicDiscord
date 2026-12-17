using Microsoft.Extensions.Configuration;
using AppleMusicDiscord.Artwork;
using AppleMusicDiscord.Media;
using AppleMusicDiscord.Presence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Forms = System.Windows.Forms;
using Drawing = System.Drawing;

namespace AppleMusicDiscord;

public partial class App : System.Windows.Application
{
    private IHost? _host;
    private Forms.NotifyIcon? _tray;
    private Drawing.Icon? _trayIcon;
    private MainWindow? _window;

    protected override async void OnStartup(System.Windows.StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            var settingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AppleMusicDiscord", "appsettings.json");
            Directory.CreateDirectory(Path.GetDirectoryName(settingsPath)!);
            if (!File.Exists(settingsPath)) await File.WriteAllTextAsync(settingsPath, DefaultSettings);

            var builder = Host.CreateApplicationBuilder();
            builder.Configuration.AddJsonFile(settingsPath, optional: false, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables("AMDC_");
            builder.Logging.ClearProviders();

            var appId = builder.Configuration["Discord:ApplicationId"] ?? "";
            if (string.IsNullOrWhiteSpace(appId)) appId = DiscordApplicationDefaults.ApplicationId;
            if (!string.IsNullOrWhiteSpace(appId)) builder.Configuration["Discord:ApplicationId"] = appId;
            var source = builder.Configuration["Media:SourceAppUserModelIdContains"] ?? "AppleMusic";

            builder.Services.AddSingleton<IMediaSessionReader>(_ => new SmtcMediaSessionReader(source));
            builder.Services.AddHttpClient<AppleArtworkResolver>(client =>
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd("AppleMusicDiscord/0.3.1");
                client.Timeout = TimeSpan.FromSeconds(8);
            });
            builder.Services.AddSingleton(sp => new DiscordPresencePublisher(appId, sp.GetRequiredService<ILogger<DiscordPresencePublisher>>()));
            builder.Services.AddSingleton<IDiscordPresencePublisher>(sp => sp.GetRequiredService<DiscordPresencePublisher>());
            builder.Services.AddSingleton<PlaybackStatusStore>(sp =>
            {
                var store = new PlaybackStatusStore();
                store.SetEnabled(builder.Configuration.GetValue("Presence:Enabled", true));
                return store;
            });
            builder.Services.AddHostedService<PresenceWorker>();

            _host = builder.Build();
            await _host.StartAsync();
            _window = new MainWindow(_host.Services.GetRequiredService<PlaybackStatusStore>(), builder.Configuration, settingsPath);
            _window.RequestExit += (_, _) => ExitApplication();
            SetupTray();

            if (string.IsNullOrWhiteSpace(appId) || e.Args.Any(x => x.Equals("--window", StringComparison.OrdinalIgnoreCase)))
                _window.Show();
            else
                _window.Hide();
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(ex.Message, "Apple Music Discord — startup error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            ExitApplication();
        }
    }

    private void SetupTray()
    {
        try
        {
            var iconInfo = GetResourceStream(new Uri("pack://application:,,,/Assets/apple-music-discord.ico", UriKind.Absolute));
            if (iconInfo is not null)
            {
                using var stream = iconInfo.Stream;
                _trayIcon = new Drawing.Icon(stream);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Could not load tray icon: {ex.Message}");
        }

        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Open Apple Music Discord", null, (_, _) => ShowWindow());
        menu.Items.Add("Pause / resume presence", null, (_, _) => _window?.TogglePresenceFromTray());
        menu.Items.Add("About & feedback", null, (_, _) => new AboutWindow().ShowDialog());
        menu.Items.Add("Contact developer on Discord", null, (_, _) => System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://discord.com/users/959754333354872852") { UseShellExecute = true }));
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => ExitApplication());

        _tray = new Forms.NotifyIcon
        {
            Text = "Apple Music Discord",
            Icon = _trayIcon ?? Drawing.SystemIcons.Application,
            ContextMenuStrip = menu,
            Visible = true
        };
        _tray.DoubleClick += (_, _) => ShowWindow();
        _tray.ShowBalloonTip(3500, "Apple Music Discord", "Running in the background. Discord activity updates when Apple Music plays.", Forms.ToolTipIcon.Info);
    }

    private void ShowWindow()
    {
        if (_window is null) return;
        _window.Show();
        _window.WindowState = System.Windows.WindowState.Normal;
        _window.Activate();
    }

    private void ExitApplication()
    {
        if (_tray is not null)
        {
            _tray.Visible = false;
            _tray.Dispose();
            _tray = null;
        }
        _trayIcon?.Dispose();
        _trayIcon = null;
        Shutdown();
    }

    protected override async void OnExit(System.Windows.ExitEventArgs e)
    {
        if (_host is not null)
        {
            try { await _host.StopAsync(TimeSpan.FromSeconds(3)); } catch { }
            _host.Dispose();
        }
        base.OnExit(e);
    }

    private const string DefaultSettings = """{"Discord":{"ApplicationId":""},"Media":{"SourceAppUserModelIdContains":"AppleMusic"},"Presence":{"PollIntervalMilliseconds":1500,"Enabled":true},"App":{"StartWithWindows":false}}""";
}