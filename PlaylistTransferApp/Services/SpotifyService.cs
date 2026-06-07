using PlaylistTransferApp.DTOs;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PlaylistTransferApp.Services
{
    public class SpotifyService : ISpotifyService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public SpotifyService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }
        public async Task<string> GetCurrentUser(string accessToken) 
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    accessToken);

            var response =
                await _httpClient.GetAsync(
                    _configuration["Spotify:CurrentUserUri"]);

            return await response.Content.ReadAsStringAsync();
        }
        public async Task<SpotifyPlayListResponse> GetUserPlaylists(string accessToken)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    accessToken);

            var response =
                await _httpClient.GetAsync(
                    _configuration["Spotify:GetUserPlaylist"]);

            var json =  await response.Content.ReadAsStringAsync();
            var spotifyPlaylists = JsonSerializer.Deserialize<SpotifyPlayListResponse>(
                json, 
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            return spotifyPlaylists;
        }
        public async Task<List<TrackDto>> GetPlaylistTracks(string playlistId, string accessToken)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);
            var response = await _httpClient.GetAsync(
                _configuration["Spotify:GetPlaylistTracks"] + $"{playlistId}/items");

            response.EnsureSuccessStatusCode();

            var json =  await response.Content.ReadAsStringAsync();

            var spotifyTracks =
                JsonSerializer.Deserialize<SpotifyTrackResponse>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            var tracks = spotifyTracks.Items.Select(x => new TrackDto
            {
                SongName = x.Item.Name,
                ArtistName = x.Item.Artists.FirstOrDefault()?.Name
            }).ToList();
            return tracks;
        }
    }
}
