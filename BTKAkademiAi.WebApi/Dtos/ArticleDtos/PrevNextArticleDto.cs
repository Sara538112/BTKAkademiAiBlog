using BTKAkademiAi.WebApi.Models;
namespace BTKAkademiAi.WebApi.Dtos
{
    public class PrevNextArticleDto
    {
        public ResultArticleDto? Prev { get; set; }
        public ResultArticleDto? Next { get; set; }
    }
}