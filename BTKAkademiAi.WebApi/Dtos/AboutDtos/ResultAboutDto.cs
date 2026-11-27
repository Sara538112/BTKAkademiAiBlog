using BTKAkademiAi.WebApi.Dtos.UserDtos;

namespace BTKAkademiAi.WebApi.Dtos.AboutDtos
{
    public class ResultAboutDto
    {
        public int ArticleCount { get; set; }
        public int CategoryCount { get; set; }
        public List<ResultUserDto> Writers { get; set; } = new();
    }
}