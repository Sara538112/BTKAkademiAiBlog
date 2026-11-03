namespace BTKAkademiAi.WebApi.Dtos.TradingVideoDtos
{
    public class ResultTradingVideoDto
    {
        public int TradingVideoId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ThumbnailImageUrl { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string EmbedVideoUrl { get; set; } = string.Empty;

        public string AppUserImageUrl { get; set; } = string.Empty;
        public string AppUserName { get; set; } = string.Empty;
        public string AppUserSurname { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;
    }
}