using BTKAkademiAi.WebUI.Dtos;
namespace BTKAkademiAi.WebUI.Dtos.ArticleDtos
{
    public class PrevNextArticleDto
    {
        public ResultArticleDto? Prev { get; set; }
        public ResultArticleDto? Next { get; set; }
    }
}