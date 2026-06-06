namespace PlaylistTransferApp.DTOs
{
    public class SpotifyTrackResponse
    {
        public List<PlaylistItem> Items { get; set; }
    }

    public class PlaylistItem
    {
        public TrackItem Item { get; set; }
    }

    public class TrackItem
    {
        public string Name { get; set; }

        public List<Artist> Artists { get; set; }
    }

    public class Artist
    {
        public string Name { get; set; }
    }
}