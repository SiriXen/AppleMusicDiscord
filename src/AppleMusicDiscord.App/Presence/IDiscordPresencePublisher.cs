using AppleMusicDiscord.Models;

namespace AppleMusicDiscord.Presence;

public interface IDiscordPresencePublisher : IAsyncDisposable
{
    Task ConnectAsync(CancellationToken cancellationToken);
    Task PublishAsync(TrackSnapshot track, CancellationToken cancellationToken);
    Task ClearAsync(CancellationToken cancellationToken);
}
