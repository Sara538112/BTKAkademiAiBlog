namespace BTKAkademiAi.WebApi.Models{
    public class TradingVideo{
        public int TradingVideoId {get; set;}
        public string Title {get; set;} = string.Empty;
        public string ThumbnailImageUrl {get; set;}=string.Empty;
        public DateTime CreatedDate {get; set;}
        public string EmbedVideoUrl {get; set;}=string.Empty;

        public int? CategoryId {get; set;}
        public Category Category {get; set;}

        public string? AppUserId {get; set;}
        public AppUser AppUser {get; set;}
    }
}