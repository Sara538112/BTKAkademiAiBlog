namespace BTKAkademiAi.WebUI.Dtos.GetTradingFeatureVideo{
    public class GetTradingFeatureVideo{
        public int TradingVideoId {get; set;}
        public string Title {get; set;} = string.Empty;
        public string ThumbnailImageUrl {get; set;}=string.Empty;
        public DateTime CreatedDate {get; set;}
        public string EmbedVideoUrl {get; set;}=string.Empty;
    }
}