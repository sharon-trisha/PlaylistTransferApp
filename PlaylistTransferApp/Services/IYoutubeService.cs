using PlaylistTransferApp.DTOs;

namespace PlaylistTransferApp.Services
{
    public interface IYoutubeService
    {
        Task<string> GetChannelInfo(string accessToken);
        Task<CreatePlaylistResponse> CreatePlaylist(string title, string accessToken);
        Task<string> SearchVideo(string query, string accessToken);
        Task<string> AddVideoToPlaylist(string playlistId, string videoId, string accessToken);
    }
}
