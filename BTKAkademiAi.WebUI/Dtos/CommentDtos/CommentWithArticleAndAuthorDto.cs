using BTKAkademiAi.WebUI.Models;
namespace BTKAkademiAi.WebUI.Dtos.CommentDtos{
    public class CommentWithArticleAndAuthorDto{
        
        public int Id { get; set; }

        public string? AppUserId { get; set; }
        public string? AppUserName { get; set; }     
        public string? AppUserSurname { get; set; }   
        public string? AppUserImageUrl { get; set; } 

        public int ArticleId { get; set; }
        public string Title {get; set;}

        public DateTime CreatedAt { get; set; }
        public string Content { get; set; }

        public bool IsConfirmed { get; set; }
        public string CommentStatus { get; set; }

        public float rating {get; set;}
    }
}