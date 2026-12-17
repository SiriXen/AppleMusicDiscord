using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Microsoft.Extensions.Configuration;
using Microsoft.Win32;

namespace AppleMusicDiscord;

public partial class MainWindow : Window
{
    private readonly PlaybackStatusStore _status;
    private readonly string _settingsPath;
    private readonly DispatcherTimer _timer;
    private string? _lastArtworkKey;
    public event EventHandler? RequestExit;

    public MainWindow(PlaybackStatusStore status, IConfiguration configuration, string settingsPath)
    {
        InitializeComponent();
        _status = status; _settingsPath = settingsPath;
        ApplicationIdBox.Password = configuration["Discord:ApplicationId"] ?? "";
        if (!string.IsNullOrWhiteSpace(ApplicationIdBox.Password))
        {
            ApplicationIdBox.IsEnabled = false;
            SettingsHint.Text = "Using the official SiriXen Discord application. No separate Developer Portal setup is needed.";
        }
        SourceMatchBox.Text = configuration["Media:SourceAppUserModelIdContains"] ?? "AppleMusic";
        PollIntervalBox.Text = configuration["Presence:PollIntervalMilliseconds"] ?? "1500";
        StartupCheck.IsChecked = IsStartupEnabled();
        PresenceEnabledCheck.IsChecked = status.Enabled;

        if (string.IsNullOrWhiteSpace(ApplicationIdBox.Password))
        {
            Title = "Apple Music Discord — First-time setup"; Width = 540; Height = 520;
            MinWidth = 520; MinHeight = 480; ResizeMode = ResizeMode.NoResize;
            WindowHeadline.Text = "Connect Discord to get started."; WindowHeadline.FontSize = 23;
            WindowSubtitle.Text = "One quick setup step. Your music stays in sync in the background.";
            NowPlayingCard.Visibility = Visibility.Collapsed; PresenceCard.Visibility = Visibility.Collapsed;
            MainContentGrid.ColumnDefinitions[0].Width = new GridLength(0);
            MainContentGrid.ColumnDefinitions[1].Width = new GridLength(0);
            MainContentGrid.ColumnDefinitions[2].Width = new GridLength(1, GridUnitType.Star);
            SettingsCard.Margin = new Thickness(0); SettingsCard.VerticalAlignment = VerticalAlignment.Center;
            FooterGrid.Visibility = Visibility.Collapsed;
            SettingsHint.Text = "Paste your Discord Application ID, then save. You can change settings later from the tray.";
        }
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _timer.Tick += (_, _) => RefreshStatus(); _timer.Start(); RefreshStatus();
    }

    public void TogglePresenceFromTray()
    {
        _status.SetEnabled(!_status.Enabled);
        PresenceEnabledCheck.IsChecked = _status.Enabled;
        RefreshStatus();
    }

    private void PresenceEnabled_Changed(object sender, RoutedEventArgs e)
    {
        if (_status is null || PresenceEnabledCheck is null) return;
        _status.SetEnabled(PresenceEnabledCheck.IsChecked == true);
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        var t = _status.Track;
        ConnectionText.Text = _status.Connection;
        ConnectionDot.Fill = _status.Connection switch
        {
            "Connected to Discord" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 205, 137)),
            "Reconnecting" or "Connecting to Discord" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 174, 72)),
            "Presence paused" => new SolidColorBrush(System.Windows.Media.Color.FromRgb(132, 138, 151)),
            _ => new SolidColorBrush(System.Windows.Media.Color.FromRgb(250, 54, 90))
        };
        TrackTitle.Text = t.HasTrack ? t.Title : "Nothing playing yet";
        TrackArtist.Text = t.HasTrack ? t.Artist : "Start playing something in Apple Music";
        TrackAlbum.Text = t.Album;
        PlaybackStateText.Text = t.State.ToString().ToUpperInvariant();
        SourceText.Text = t.HasTrack ? "APPLE MUSIC" : "WAITING FOR MEDIA";
        PresenceButton.Content = _status.Enabled ? "Pause presence" : "Resume presence";
        PresenceHint.Text = _status.Enabled ? "Presence is enabled." : "Presence is paused; Discord activity will be cleared.";

        if (t.Duration is { } duration && t.Position is { } position && duration.TotalSeconds > 0)
        {
            var live = t.State == AppleMusicDiscord.Models.PlaybackState.Playing
                ? position + (DateTimeOffset.UtcNow - t.ObservedAt) : position;
            PlaybackProgress.Value = Math.Clamp(live.TotalSeconds / duration.TotalSeconds * 100, 0, 100);
        }
        else PlaybackProgress.Value = 0;

        UpdateArtwork(t.ArtworkUri);
    }

    private void UpdateArtwork(Uri? uri)
    {
        var key = uri?.IsAbsoluteUri == true ? uri.AbsoluteUri : null;
        if (string.Equals(key, _lastArtworkKey, StringComparison.OrdinalIgnoreCase)) return;
        _lastArtworkKey = key;
        if (key is null)
        {
            ArtworkImage.Source = null; ArtworkFallback.Visibility = Visibility.Visible; return;
        }
        try
        {
            var image = new BitmapImage();
            image.BeginInit(); image.CacheOption = BitmapCacheOption.OnLoad;
            image.CreateOptions = BitmapCreateOptions.IgnoreImageCache; image.UriSource = uri;
            image.EndInit(); image.Freeze();
            ArtworkImage.Opacity = 0; ArtworkImage.Source = image; ArtworkImage.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(220))); ArtworkFallback.Visibility = Visibility.Collapsed;
        }
        catch
        {
            ArtworkImage.Source = null; ArtworkFallback.Visibility = Visibility.Visible; _lastArtworkKey = null;
        }
    }

    private void About_Click(object sender, RoutedEventArgs e) => new AboutWindow { Owner = this }.ShowDialog();
    private void CreatorDiscord_Click(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
    {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true }); e.Handled = true;
    }
    private void PresenceButton_Click(object sender, RoutedEventArgs e) => TogglePresenceFromTray();
    private void Minimize_Click(object sender, RoutedEventArgs e) => Hide();

    private async void SaveSettings_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(PollIntervalBox.Text, out var interval) || interval is < 750 or > 10000)
        {
            SettingsHint.Text = "Refresh interval must be between 750 and 10000 milliseconds."; return;
        }
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!);
            var settings = File.Exists(_settingsPath)
                ? JsonNode.Parse(await File.ReadAllTextAsync(_settingsPath)) as JsonObject ?? new JsonObject()
                : new JsonObject();
            settings["Discord"] ??= new JsonObject(); settings["Media"] ??= new JsonObject();
            settings["Presence"] ??= new JsonObject(); settings["App"] ??= new JsonObject();
            settings["Discord"]!["ApplicationId"] = ApplicationIdBox.Password.Trim();
            settings["Media"]!["SourceAppUserModelIdContains"] = string.IsNullOrWhiteSpace(SourceMatchBox.Text) ? "AppleMusic" : SourceMatchBox.Text.Trim();
            settings["Presence"]!["PollIntervalMilliseconds"] = interval;
            settings["Presence"]!["Enabled"] = PresenceEnabledCheck.IsChecked == true;
            settings["App"]!["StartWithWindows"] = StartupCheck.IsChecked == true;
            await File.WriteAllTextAsync(_settingsPath, settings.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            SetStartup(StartupCheck.IsChecked == true);
            SettingsHint.Text = "Settings saved. Restart required to apply source and polling changes.";
            if (System.Windows.MessageBox.Show("Settings saved. Restart Apple Music Discord now?", "Restart required", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                RestartApplication();
        }
        catch (Exception ex) { SettingsHint.Text = "Could not save settings: " + ex.Message; }
    }

    private static bool IsStartupEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run");
        return key?.GetValue("AppleMusicDiscord") is string;
    }

    private static void SetStartup(bool enabled)
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true)
            ?? Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run")
            ?? throw new InvalidOperationException("Cannot access Windows startup settings.");
        if (enabled)
        {
            var exe = Environment.ProcessPath ?? Process.GetCurrentProcess().MainModule?.FileName;
            if (!string.IsNullOrWhiteSpace(exe)) key.SetValue("AppleMusicDiscord", $"\"{exe}\" --minimized");
        }
        else key.DeleteValue("AppleMusicDiscord", false);
    }

    private void RestartApplication()
    {
        var exe = Environment.ProcessPath ?? Process.GetCurrentProcess().MainModule?.FileName;
        if (string.IsNullOrWhiteSpace(exe)) { SettingsHint.Text = "Could not determine the executable. Close and reopen the app manually."; return; }
        if (System.Windows.Application.Current is App app) app.RequestRestart(exe);
        else RequestExit?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        if (!System.Windows.Application.Current.Dispatcher.HasShutdownStarted) { e.Cancel = true; Hide(); return; }
        _timer.Stop(); base.OnClosing(e);
    }
}