namespace PlaylistTransferApp.DTOs
{
    public class SpotifyPlayListResponse
    {
        public int Total { get; set; }
        public List<Item> Items { get; set; } = new List<Item>();
        public class Item
        {
            public ExternalUrl External_urls { get; set; }
            public string Name { get; set; }
            public string Id { get; set; }
        }
        public class ExternalUrl
        {
            public string Spotify { get; set; }
        }
    }
}
