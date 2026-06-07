using PlaylistTransferApp.DTOs;

namespace PlaylistTransferApp.Services
{
    public interface ITransferService
    {
        Task TransferPlaylist(TransferPlaylistRequest transferPlaylistRequest);
    }
}
