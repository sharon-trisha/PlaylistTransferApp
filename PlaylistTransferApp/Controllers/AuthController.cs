using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlaylistTransferApp.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [HttpGet("spotify/login")]
        public IActionResult SpotifyLogin()
        {
            var clientId = _configuration["Spotify:ClientId"];

            var redirectUri = _configuration["Spotify:RedirectUri"];
                //"http://127.0.0.1:7279/api/auth/spotify/callback";

            var scopes =
                "playlist-read-private playlist-read-collaborative";

            var authUrl =
                $"https://accounts.spotify.com/authorize" +
                $"?client_id={clientId}" +
                $"&response_type=code" +
                $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                $"&scope={Uri.EscapeDataString(scopes)}";

            return Redirect(authUrl);
            //return Ok(authUrl);
        }

        [HttpGet("spotify/callback")]
        public async Task<IActionResult> SpotifyCallback(string code)
        {
            var clientId = _configuration["Spotify:ClientId"];
            var clientSecret = _configuration["Spotify:ClientSecret"];
            var redirectUri = _configuration["Spotify:RedirectUri"];
            using var httpClient = new HttpClient();

            var requestBody = new FormUrlEncodedContent(
            [
                new KeyValuePair<string, string>("grant_type", "authorization_code"),
                new KeyValuePair<string, string>("code", code),
                new KeyValuePair<string, string>("redirect_uri", redirectUri),
                new KeyValuePair<string, string>("client_id", clientId),
                new KeyValuePair<string, string>("client_secret", clientSecret)
            ]);
            var response = await httpClient.PostAsync(
                "https://accounts.spotify.com/api/token",
                requestBody);

            var result = await response.Content.ReadAsStringAsync();

            return Ok(result);
            //return Ok(new
            //{
            //    AuthorizationCode = code
            //});
        }

        [HttpGet("spotify/me")]
        public async Task<IActionResult> GetCurrentUser(string accessToken)
        {
            using var httpClient = new HttpClient();

            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer",
                    accessToken);

            var response = await httpClient.GetAsync(
                "https://api.spotify.com/v1/me");

            var result = await response.Content.ReadAsStringAsync();

            return Ok(result);
        }

        [HttpGet("spotify/playlists")]
        public async Task<IActionResult> GetPlaylists(string accessToken)
        {
            using var httpClient = new HttpClient();

            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer",
                    accessToken);

            var response = await httpClient.GetAsync(
                "https://api.spotify.com/v1/me/playlists");

            var result = await response.Content.ReadAsStringAsync();

            return Ok(result);
        }

    }
}
