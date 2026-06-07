using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlaylistTransferApp.DTOs;
using PlaylistTransferApp.Services;

namespace PlaylistTransferApp.Controllers
{
    [Route("api/transfer")]
    [ApiController]
    public class TransferController : ControllerBase
    {
        private readonly ITransferService _transferService;
        public TransferController(ITransferService transferService)
        {
            _transferService = transferService;
        }
        [HttpPost]
        public async Task<IActionResult> Transfer(TransferPlaylistRequest request)
        {
            await _transferService
                .TransferPlaylist(request);

            return Ok();
        }
    }
}
