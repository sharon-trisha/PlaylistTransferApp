using PlaylistTransferApp.DTOs;

namespace PlaylistTransferApp.Services
{
    public interface ISpotifyService
    {
        public Task<string> GetCurrentUser(string accessToken);
        public Task<string> GetUserPlaylists(string accessToken);
        public Task<List<TrackDto>> GetPlaylistTracks(string playlistId, string accessToken);

    }
}
