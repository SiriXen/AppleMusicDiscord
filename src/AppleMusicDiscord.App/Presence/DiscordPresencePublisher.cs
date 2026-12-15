using AppleMusicDiscord.Models;

namespace AppleMusicDiscord.Presence;

/// <summary>
/// Discord RPC transport will be implemented after selecting and validating
/// a maintained RPC client package. This placeholder deliberately fails
/// clearly rather than claiming to publish presence when it cannot.
/// </summary>
public sealed class DiscordPresencePublisher : IDiscordPresencePublisher
{
    public Task ConnectAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        throw new NotImplementedException(
            "Discord RPC transport is not implemented yet. See docs/IMPLEMENTATION.md.");
    }

    public Task PublishAsync(TrackSnapshot track, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        throw new NotImplementedException("Discord RPC transport is not implemented yet.");
    }

    public Task ClearAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
