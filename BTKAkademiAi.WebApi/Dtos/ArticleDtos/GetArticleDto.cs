using BTKAkademiAi.WebApi.Models;

namespace BTKAkademiAi.WebApi.Dtos
{
    public class GetArticleDto
    {
        public string Title { get; set; } = string.Empty;
        public string CoverImageUrl { get; set; } = string.Empty;
        public string MainImageUrl { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public int CategoryId { get; set; }
    }
}