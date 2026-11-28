using BTKAkademiAi.WebUI.Models;

namespace BTKAkademiAi.WebUI.Dtos.CommentDtos
{
    public class ResultVisitorCommentDto
    {
        public int Id { get; set; }
        public string? VisitorName { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public float Rating { get; set; } 
    }
}