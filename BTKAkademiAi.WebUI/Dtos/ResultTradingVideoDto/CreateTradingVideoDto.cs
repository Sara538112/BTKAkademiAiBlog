namespace BTKAkademiAi.WebUI.Dtos.ResultTradingVideoDto
{
    public class CreateTradingVideoDto
    {
        public string Title { get; set; } = string.Empty;
        public string ThumbnailImageUrl { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string EmbedVideoUrl { get; set; } = string.Empty;

        public int? CategoryId { get; set; }
        public string? AppUserId { get; set; }
    }
}