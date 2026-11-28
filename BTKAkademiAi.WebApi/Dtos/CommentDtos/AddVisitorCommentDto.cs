using BTKAkademiAi.WebApi.Models;
namespace BTKAkademiAi.WebApi.Dtos.CommentDtos{
    public class AddVisitorCommentDto{

        public int ArticleId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string VisitorName { get; set; } = string.Empty;
        public string? VisitorEmail { get; set; }
        public int Rating { get; set; }  

    }
}