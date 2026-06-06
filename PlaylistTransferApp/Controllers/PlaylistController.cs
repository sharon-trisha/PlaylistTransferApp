using Microsoft.AspNetCore.Mvc;
using PlaylistTransferApp.Services;

namespace PlaylistTransferApp.Controllers
{
    [Route("api/playlists")]
    [ApiController]
    public class PlaylistController : ControllerBase
    {
        private readonly ISpotifyService _spotifyService;

        public PlaylistController(
            ISpotifyService spotifyService)
        {
            _spotifyService = spotifyService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPlaylists(
            string accessToken)
        {
            var result =
                await _spotifyService
                    .GetUserPlaylists(accessToken);

            return Ok(result);
        }
        [HttpGet("{playlistId}/tracks")]
        public async Task<IActionResult> GetTracks(string playlistId, string accessToken)
        {
            var tracks = await _spotifyService
                .GetPlaylistTracks(
                    playlistId,
                    accessToken);

            return Ok(tracks);
        }
    }
}