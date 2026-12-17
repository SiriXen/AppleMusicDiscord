using System.Diagnostics;
using System.Windows;
namespace AppleMusicDiscord;
public partial class AboutWindow : Window
{
    private const string DiscordUrl = "https://discord.com/users/959754333354872852";
    private const string FeedbackUrl = "https://github.com/SiriXen/AppleMusicDiscord/issues/new";
    public AboutWindow() => InitializeComponent();
    private static void Open(string url) => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    private void Discord_Click(object sender, RoutedEventArgs e) => Open(DiscordUrl);
    private void GitHub_Click(object sender, RoutedEventArgs e) => Open(FeedbackUrl);
    private void Logs_Click(object sender, RoutedEventArgs e)
    {
        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AppleMusicDiscord", "logs");
        Directory.CreateDirectory(path); Open(path);
    }
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}