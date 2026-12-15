using AppleMusicDiscord.Models;

namespace AppleMusicDiscord.Media;

public interface IMediaSessionReader
{
    Task<TrackSnapshot> ReadAsync(CancellationToken cancellationToken);
}
