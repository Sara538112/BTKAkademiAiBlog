namespace BTKAkademiAi.WebUI.Dtos.ResultTradingVideoDto{
    public class ResultTradingVideoDto{
        public int TradingVideoId {get; set;}
        public string Title {get; set;} = string.Empty;
        public string ThumbnailImageUrl {get; set;}=string.Empty;
        public DateTime CreatedDate {get; set;}
        public string EmbedVideoUrl {get; set;}=string.Empty;

        public string AppUserImageUrl {get; set;}=string.Empty;
        
        public string? AppUserId { get; set; }
        public string? AppUserName { get; set; }     
        public string? AppUserSurname { get; set; } 
        public string CategoryName {get; set;}=string.Empty;
    }
} 