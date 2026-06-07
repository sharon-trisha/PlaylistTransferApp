namespace PlaylistTransferApp.DTOs
{
    public class CreatePlaylistResponse
    {
        public string id { get; set; }
        public Snippet snippet { get; set; }
        public class Snippet
        {
            public string title { get; set; }
            public string description { get; set; }
        }
    }
}
