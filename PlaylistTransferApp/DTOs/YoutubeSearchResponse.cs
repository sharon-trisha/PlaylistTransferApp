namespace PlaylistTransferApp.DTOs
{
    public class YoutubeSearchResponse
    {
        public List<SearchItem> Items { get; set; }
        
        public class SearchItem
        {
            public SearchId Id { get; set;}
        }
        public class SearchId
        {
            public string VideoId { get; set; }
        }

        
    }
}
