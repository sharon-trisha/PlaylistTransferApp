
using PlaylistTransferApp.DTOs;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PlaylistTransferApp.Services
{
    public class YoutubeService : IYoutubeService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        public YoutubeService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> GetChannelInfo(string accessToken)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    accessToken);
            var response = await _httpClient.GetAsync(_configuration["Google:GetChannelInfo"]);
            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadAsStringAsync();
        }

        public async Task<CreatePlaylistResponse> CreatePlaylist(string title, string accessToken)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    accessToken);

            var body = new
            {
                snippet = new
                {
                    title = title,
                    description = "Playlist created by PlaylistTransferApp"
                },
                status = new
                {
                    privacyStatus = "private"
                }
            };
            var json = JsonSerializer.Serialize(body);
            var content =new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
            _configuration["Google:PostPlaylist"],
            content);

            var result = await response.Content.ReadAsStringAsync();

            //return result;


            var createPlaylistResponse = JsonSerializer.Deserialize<CreatePlaylistResponse>(result,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            return createPlaylistResponse;
        }

        public async Task<string> SearchVideo(string query, string accessToken)
        {

            _httpClient.DefaultRequestHeaders.Authorization = new 
                AuthenticationHeaderValue(
                "Bearer",
                accessToken);

            var response =
                await _httpClient.GetAsync(
                    _configuration["Google:SearchVideoUri"] + $"{Uri.EscapeDataString(query)}");
            
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var searchResponse = JsonSerializer.Deserialize<YoutubeSearchResponse>(json, 
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            return searchResponse.Items.First().Id.VideoId;
        }

        public async Task<string> AddVideoToPlaylist(string playlistId, string videoId, string accessToken)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new
                AuthenticationHeaderValue(
                "Bearer",
                accessToken);
            var body = new
            {
                snippet = new
                {
                    playlistId = playlistId,
                    resourceId = new
                    {
                        kind = "youtube#video",
                        videoId = videoId
                    } 
                    
                },
                status = new
                {
                    privacyStatus = "private"
                }
            };

            var json = JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                _configuration["Google:AddVideoUri"], content);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            return result;
        }




    }
}
