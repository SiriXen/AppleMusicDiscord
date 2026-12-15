using AppleMusicDiscord.Models;
namespace AppleMusicDiscord;
public sealed class PlaybackStatusStore
{
 private readonly object _sync=new();private TrackSnapshot _track=TrackSnapshot.Empty;private string _connection="Starting";private bool _enabled=true;
 public TrackSnapshot Track{get{lock(_sync)return _track;}}public string Connection{get{lock(_sync)return _connection;}}public bool Enabled{get{lock(_sync)return _enabled;}}
 public void SetTrack(TrackSnapshot value){lock(_sync)_track=value;}public void SetConnection(string value){lock(_sync)_connection=value;}public void SetEnabled(bool value){lock(_sync)_enabled=value;}
}