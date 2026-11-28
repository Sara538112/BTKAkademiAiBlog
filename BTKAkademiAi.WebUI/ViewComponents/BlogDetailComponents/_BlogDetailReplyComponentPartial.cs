using Microsoft.AspNetCore.Mvc;
using BTKAkademiAi.WebUI.Dtos.CommentDtos;

public class _BlogDetailReplyComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke(int id)
    {
        return View(new AddVisitorCommentDto { ArticleId = id });
    }
}