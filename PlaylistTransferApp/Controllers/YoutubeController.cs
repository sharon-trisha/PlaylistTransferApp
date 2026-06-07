using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlaylistTransferApp.DTOs;
using PlaylistTransferApp.Services;

namespace PlaylistTransferApp.Controllers
{
    [Route("api/youtube")]
    [ApiController]
    public class YouTubeController : ControllerBase
    {
        private readonly IYoutubeService _youTubeService;
        public YouTubeController(
            IYoutubeService youTubeService)
        {
            _youTubeService = youTubeService;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetChannel(
            string accessToken)
        {
            var result =
                await _youTubeService
                    .GetChannelInfo(accessToken);

            return Ok(result);
        }

        [HttpPost("playlist")]
        public async Task<IActionResult> CreatePlaylist(CreatePlaylistRequest request, string accessToken)
        {
            var result =
                await _youTubeService.CreatePlaylist(
                    request.Title,
                    accessToken);

            return Ok(result);
        }
        [HttpGet("search")]
        public async Task<IActionResult> SearchVideo(string query, string accessToken)
        {
            var result = await _youTubeService.SearchVideo(
                query,
                accessToken);

            return Ok(result);
        }

        [HttpPost("playlist/Video")]
        public async Task<IActionResult> AddPlaylistVideo(AddVideoRequest request, string accessToken)
        {
            var result = await _youTubeService.AddVideoToPlaylist(request.PlaylistId, request.VideoId, accessToken);
            return Ok(result);
        }
    }
}
