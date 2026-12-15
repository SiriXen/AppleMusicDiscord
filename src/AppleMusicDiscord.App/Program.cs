using AppleMusicDiscord.Media;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AppleMusicDiscord;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        using var loggerFactory = LoggerFactory.Create(builder =>
            builder.AddSimpleConsole(options =>
            {
                options.SingleLine = true;
                options.TimestampFormat = "HH:mm:ss ";
            }));

        var logger = loggerFactory.CreateLogger("AppleMusicDiscord");
        try
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables("AMDC_")
                .Build();

            logger.LogInformation("AppleMusicDiscord starting.");
            logger.LogInformation("Configuration loaded. Discord publishing is not enabled until RPC transport is implemented.");

            if (args.Contains("--probe-smtc", StringComparer.OrdinalIgnoreCase))
            {
                var reader = new SmtcMediaSessionReader();
                var track = await reader.ReadAsync(CancellationToken.None);

                logger.LogInformation(
                    "SMTC snapshot: State={State}, Title={Title}, Artist={Artist}, Album={Album}, Position={Position}, Duration={Duration}",
                    track.State, track.Title, track.Artist, track.Album, track.Position, track.Duration);

                return 0;
            }

            var applicationId = configuration["Discord:ApplicationId"];
            logger.LogInformation("Discord application ID configured: {Configured}",
                !string.IsNullOrWhiteSpace(applicationId) &&
                applicationId != "REPLACE_WITH_YOUR_DISCORD_APPLICATION_ID");

            logger.LogInformation("Run with --probe-smtc to inspect the active Windows media session.");
            return 0;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Application failed.");
            return 1;
        }
    }
}
