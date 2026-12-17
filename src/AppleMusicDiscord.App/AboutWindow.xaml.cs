using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using System.Windows;

namespace AppleMusicDiscord;

public partial class AboutWindow : Window
{
    private const string DiscordUrl = "https://discord.com/users/959754333354872852";
    private const string FeedbackUrl = "https://github.com/SiriXen/AppleMusicDiscord/issues/new";
    private const string LatestReleaseApi = "https://api.github.com/repos/SiriXen/AppleMusicDiscord/releases/latest";
    private static readonly HttpClient UpdateClient = CreateUpdateClient();
    private string? _latestReleaseUrl;

    public AboutWindow() => InitializeComponent();

    private static HttpClient CreateUpdateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AppleMusicDiscord-UpdateChecker/0.3.2");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    private static void Open(string url) => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    private void Discord_Click(object sender, RoutedEventArgs e) => Open(DiscordUrl);
    private void GitHub_Click(object sender, RoutedEventArgs e) => Open(FeedbackUrl);

    private void Logs_Click(object sender, RoutedEventArgs e)
    {
        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AppleMusicDiscord", "logs");
        Directory.CreateDirectory(path);
        Open(path);
    }

    private async void CheckUpdates_Click(object sender, RoutedEventArgs e)
    {
        UpdateStatus.Text = "Checking GitHub Releases…";
        OpenReleaseButton.Visibility = Visibility.Collapsed;
        _latestReleaseUrl = null;
        try
        {
            using var response = await UpdateClient.GetAsync(LatestReleaseApi);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                UpdateStatus.Text = "No public release has been published yet.";
                return;
            }

            response.EnsureSuccessStatusCode();
            await using var stream = await response.Content.ReadAsStreamAsync();
            using var json = await JsonDocument.ParseAsync(stream);
            var root = json.RootElement;
            var tag = root.TryGetProperty("tag_name", out var tagValue) ? tagValue.GetString() : null;
            var url = root.TryGetProperty("html_url", out var urlValue) ? urlValue.GetString() : null;

            if (string.IsNullOrWhiteSpace(tag) || !Uri.TryCreate(url, UriKind.Absolute, out var releaseUri) || releaseUri.Host != "github.com")
            {
                UpdateStatus.Text = "GitHub returned incomplete release information.";
                return;
            }

            var currentText = typeof(AboutWindow).Assembly.GetName().Version?.ToString(3) ?? "0.3.2";
            var latestText = tag.TrimStart('v', 'V');
            _latestReleaseUrl = releaseUri.AbsoluteUri;

            if (!Version.TryParse(currentText, out var current) || !Version.TryParse(latestText, out var latest))
            {
                UpdateStatus.Text = $"Latest release: {tag}. Review its release notes.";
                OpenReleaseButton.Visibility = Visibility.Visible;
                return;
            }

            if (latest > current)
            {
                UpdateStatus.Text = $"Update available: {tag}. Review the official release notes before installing.";
                OpenReleaseButton.Visibility = Visibility.Visible;
            }
            else
            {
                _latestReleaseUrl = null;
                UpdateStatus.Text = $"You're up to date (v{currentText}).";
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException)
        {
            UpdateStatus.Text = "Could not check for updates. Check your internet connection and try again.";
        }
    }

    private void OpenRelease_Click(object sender, RoutedEventArgs e)
    {
        if (_latestReleaseUrl is not null) Open(_latestReleaseUrl);
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}