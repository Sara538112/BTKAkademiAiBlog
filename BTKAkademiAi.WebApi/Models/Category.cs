namespace BTKAkademiAi.WebApi.Models
{
    public class Category
    {
        public int categoryId { get; set; }
        public string categoryName { get; set; } = string.Empty;

        public List<Article> Articles { get; set; } = new List<Article>();
        public List<TradingVideo> TradingVideos { get; set; } = new List<TradingVideo>();
    }
}