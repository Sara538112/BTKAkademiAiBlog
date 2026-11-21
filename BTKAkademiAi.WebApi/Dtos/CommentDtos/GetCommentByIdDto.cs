using BTKAkademiAi.WebApi.Models;

namespace BTKAkademiAi.WebApi.Dtos.CommentDtos
{
    public class GetCommentByIdDto
    {
        public int Id { get; set; }
        
        public string? AppUserId { get; set; }
        public string? AppUserName { get; set; }     
        public string? AppUserSurname { get; set; }   
        public string? AppUserImageUrl { get; set; } 

        public int ArticleId { get; set; }

        public DateTime CreatedAt { get; set; }
        public string Content { get; set; }

        public bool IsConfirmed { get; set; }
        public string CommentStatus { get; set; }
        public float rating {get; set;}

    }
}