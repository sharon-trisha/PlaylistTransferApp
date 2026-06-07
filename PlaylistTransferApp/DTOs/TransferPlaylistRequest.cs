namespace PlaylistTransferApp.DTOs
{
    public class TransferPlaylistRequest
    {
        public string SpotifyPlaylistId { get; set; }

        public string SpotifyAccessToken { get; set; }

        public string YouTubeAccessToken { get; set; }

        public string PlaylistName { get; set; }
    }
}
