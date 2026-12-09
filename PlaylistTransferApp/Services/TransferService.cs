using PlaylistTransferApp.DTOs;

namespace PlaylistTransferApp.Services
{
    public class TransferService : ITransferService
    {
        private readonly HttpClient _httpClient;
        private readonly ISpotifyService _spotifyService;
        private readonly IYoutubeService _youtubeService;
        public TransferService(ISpotifyService spotifyService, IYoutubeService youtubeService) 
        {
            _spotifyService = spotifyService;
            _youtubeService = youtubeService;
        }
        public async Task TransferPlaylist(TransferPlaylistRequest transferPlaylistRequest)
        {
            var tracks = await _spotifyService.GetPlaylistTracks(
                transferPlaylistRequest.SpotifyPlaylistId, 
                transferPlaylistRequest.SpotifyAccessToken);
            var youtubePlaylist = await _youtubeService.CreatePlaylist(
                transferPlaylistRequest.PlaylistName, 
                transferPlaylistRequest.YouTubeAccessToken);
            var addedVideos = new HashSet<string>();
            foreach (var track in tracks)
            {
                var searchQuery = $"{track.SongName} {track.ArtistName}";
                var videoId = await _youtubeService.SearchVideo(searchQuery, transferPlaylistRequest.YouTubeAccessToken);
                if (addedVideos.Contains(videoId))
                    continue;
                
                var res = await _youtubeService.AddVideoToPlaylist(youtubePlaylist.id, videoId, transferPlaylistRequest.YouTubeAccessToken);

                addedVideos.Add(videoId);
                await Task.Delay(500);
            }
        }
    }
}
