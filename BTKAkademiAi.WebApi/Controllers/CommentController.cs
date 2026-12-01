using Microsoft.EntityFrameworkCore;
using BTKAkademiAi.WebApi.Data;
using BTKAkademiAi.WebApi.Models;
using BTKAkademiAi.WebApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using BTKAkademiAi.WebApi.Dtos.CommentDtos;


namespace BTKAkademiAi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CommentController : ControllerBase{
        private readonly BlogAiContext _context;
        private readonly IMapper _mapper;

        public CommentController(BlogAiContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

       [HttpGet]
        public async Task<IActionResult> CommentList()
        {
            var values = await _context.Comments.Include(y => y.AppUser)
                .ToListAsync();

            var dto = _mapper.Map<List<ResultCommentDto>>(values);
            return Ok(dto);
        }
        [HttpPost]
        public IActionResult CreateComment(CreateCommentDto commentDto){

            commentDto.CreatedAt = DateTime.Now;
            
            if (string.IsNullOrWhiteSpace(commentDto.AppUserId))
            commentDto.AppUserId = null;
            
            var comment = _mapper.Map<Comment>(commentDto);
            _context.Comments.Add(comment);
            _context.SaveChanges();
            return Ok(comment);
        }
        
        [HttpDelete]
        public IActionResult DeleteComment(int id){
            var comment = _context.Comments.Find(id);
            if(comment == null){
                return NotFound();
            }
            _context.Comments.Remove(comment);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpGet("{id}")]
        public IActionResult GetComment(int id){
            var comment = _context.Comments.Find(id);
            return Ok(_mapper.Map<GetCommentByIdDto>(comment));
        }

        [HttpPut("ChangeStatus")]
        public IActionResult ChangeStatus(ChangeCommentStatusDto dto)
        {
            var comment = _context.Comments.Find(dto.Id);
            if (comment == null)
                return NotFound();

            comment.CommentStatus = dto.Status;
            comment.IsConfirmed = dto.Status == "Onaylandi";

            _context.SaveChanges();
            return NoContent();
        }

        [HttpPut]
        public IActionResult UpdateComment( UpdateCommentDto commentDto){
            var comment = _mapper.Map<Comment>(commentDto);
            _context.Comments.Update(comment);
            _context.SaveChanges();
            return Ok(comment);
        }

        [HttpGet("CommentWithArticleAndAuthor")]
        public async Task<IActionResult> CommentWithArticleAndAuthor(int? articleId)
        {
            var query = _context.Comments
                .Include(c => c.Article)
                .Include(c => c.AppUser)
                .AsQueryable();

            if (articleId.HasValue)
                query = query.Where(c => c.ArticleId == articleId.Value);

            var values = await query.ToListAsync();
            return Ok(_mapper.Map<List<CommentWithArticleAndAuthorDto>>(values));
        }


        [HttpPost("AddVisitorComment")]
        public IActionResult AddVisitorComment(AddVisitorCommentDto dto)
        {
            var comment = _mapper.Map<Comment>(dto);
            _context.Comments.Add(comment);
            _context.SaveChanges();
            return Ok(new { comment.Id });
        }

        [HttpGet("VisitorComments/{articleId}")]
        public async Task<IActionResult> VisitorComments(int articleId)
        {
            var values = await _context.Comments
                .Where(c => c.ArticleId == articleId && c.AppUserId == null && c.IsConfirmed)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return Ok(_mapper.Map<List<ResultVisitorCommentDto>>(values));
        }
        

    }
        public class ChangeCommentStatusDto
        {
            public int Id { get; set; }
            public string Status { get; set; } = string.Empty;
        }
}