using Microsoft.AspNetCore.Mvc;
namespace BTKAkademiAi.WebApi.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string? AppUserId { get; set; }
        public AppUser AppUser { get; set; }

        public string? VisitorName { get; set; }
        public string? VisitorEmail { get; set; }

        public int ArticleId { get; set; }
        public Article Article { get; set; }

        public DateTime CreatedAt { get; set; }
        public string Content { get; set; }

        public bool IsConfirmed { get; set; }
        public string CommentStatus { get; set; } // "Confirmed" or "Unconfirmed"

        public float rating {get; set;}
    }
}