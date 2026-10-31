namespace BTKAkademiAi.WebApi.Dtos
{
    public class ResultArticleDto
    {
        public int ArticleId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CoverImageUrl { get; set; } = string.Empty;
        public string MainImageUrl { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool IsSlider { get; set; }

        public string? AppUserName { get; set; }     
        public string? AppUserSurname { get; set; }   
        public string? AppUserImageUrl { get; set; } 
    }
}