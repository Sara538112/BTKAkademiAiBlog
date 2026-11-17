namespace BTKAkademiAi.WebApi.Models{
    public class Article{
        public int ArticleId {get; set;}
        public string Title {get; set;} = string.Empty;
        public string CoverImageUrl {get; set;} = string.Empty;
        public string MainImageUrl {get; set;} = string.Empty;
        public string Content {get; set;} = string.Empty;
        public DateTime CreatedDate {get; set;}

        public int CategoryId {get; set;}
        public Category Category {get; set;}
        public bool IsSlider {get; set;}

        public string? AppUserId {get; set;}
        public AppUser AppUser {get; set;}

        public List<Comment> Comments {get; set;}

    }
}