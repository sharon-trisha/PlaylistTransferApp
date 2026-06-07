using PlaylistTransferApp.DTOs;

namespace PlaylistTransferApp.Services
{
    public interface ISpotifyService
    {
        public Task<string> GetCurrentUser(string accessToken);
        public Task<SpotifyPlayListResponse> GetUserPlaylists(string accessToken);
        public Task<List<TrackDto>> GetPlaylistTracks(string playlistId, string accessToken);

    }
}
