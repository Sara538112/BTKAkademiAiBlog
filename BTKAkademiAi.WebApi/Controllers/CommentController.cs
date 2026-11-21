using Microsoft.EntityFrameworkCore;
using BTKAkademiAi.WebApi.Data;
using BTKAkademiAi.WebApi.Models;
using BTKAkademiAi.WebApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using BTKAkademiAi.WebApi.Dtos.RegisterDtos;
using BTKAkademiAi.WebApi.Dtos.CommentDtos;
using Microsoft.AspNetCore.Identity;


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

        [HttpPut]
        public IActionResult UpdateComment( UpdateCommentDto commentDto){
            var comment = _mapper.Map<Comment>(commentDto);
            _context.Comments.Update(comment);
            _context.SaveChanges();
            return Ok(comment);
        }

        [HttpGet("CommentWithArticleAndAuthor")]
        public async Task<IActionResult> CommentWithArticleAndAuthor(){
            var values = await _context.Comments.Include(a => a.Article).Include(y => y.AppUser)
                .ToListAsync();

            var dto = _mapper.Map<List<CommentWithArticleAndAuthorDto>>(values);
            return Ok(dto);
        }
    }

}