using PlaylistTransferApp.DTOs;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PlaylistTransferApp.Services
{
    public class SpotifyService : ISpotifyService
    {
        private readonly HttpClient _httpClient;

        public SpotifyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<string> GetCurrentUser(string accessToken) 
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    accessToken);

            var response =
                await _httpClient.GetAsync(
                    "https://api.spotify.com/v1/me");

            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> GetUserPlaylists(string accessToken)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    accessToken);

            var response =
                await _httpClient.GetAsync(
                    "https://api.spotify.com/v1/me/playlists");

            return await response.Content.ReadAsStringAsync();
        }
        public async Task<List<TrackDto>> GetPlaylistTracks(string playlistId, string accessToken)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);
            var response = await _httpClient.GetAsync(
                $"https://api.spotify.com/v1/playlists/{playlistId}/items");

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
