using Microsoft.EntityFrameworkCore;
using BTKAkademiAi.WebApi.Data;
using BTKAkademiAi.WebApi.Models;
using BTKAkademiAi.WebApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AutoMapper.QueryableExtensions;


namespace BTKAkademiAi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class BlogController : ControllerBase{
        private readonly BlogAiContext _context;
        private readonly IMapper _mapper;

        public BlogController(BlogAiContext context , IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

       [HttpGet]
        public async Task<IActionResult> BlogList()
        {
            var values = await _context.Articles.Include(a => a.Category).Include(y => y.AppUser)
                .ToListAsync();

            var dto = _mapper.Map<List<ResultArticleDto>>(values);
            return Ok(dto);
        }
        [HttpPost]
        public IActionResult CreateBlog(CreateArticleDto blogDto){

            blogDto.CreatedDate = DateTime.Now;
            
            if (string.IsNullOrWhiteSpace(blogDto.AppUserId))
            blogDto.AppUserId = null;
            
            var blog = _mapper.Map<Article>(blogDto);
            _context.Articles.Add(blog);
            _context.SaveChanges();
            return Ok(blog);
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBlog(int id)
        {
            var blog = await _context.Articles.FindAsync(id);
            if (blog == null)
                return NotFound();

            _context.Articles.Remove(blog);
            await _context.SaveChangesAsync();
            return NoContent();
        }

       [HttpGet("{id}")]
        public async Task<IActionResult> GetBlog(int id)
        {
            var blog = await _context.Articles
                .Include(a => a.Category)
                .Include(a => a.AppUser)
                .FirstOrDefaultAsync(a => a.ArticleId == id);

            if (blog == null)
                return NotFound();

            return Ok(_mapper.Map<ResultArticleDto>(blog));
        }

       [HttpPut]
        public IActionResult UpdateBlog(UpdateArticleDto blogDto)
        {
            var blog = _context.Articles.Find(blogDto.ArticleId);
            if (blog == null)
                return NotFound("Makale bulunamadı");

            _mapper.Map(blogDto, blog);   // mevcut kaydın üzerine yazar, AppUserId'ye dokunmaz

            _context.SaveChanges();
            return Ok(new { blog.ArticleId, blog.AppUserId });
        }

        [HttpGet("GetRandomArticles")]
        public async Task<IActionResult> GetRandomArticles(){
            var values = await _context.Articles.Include(a => a.AppUser)
                                                .Include(a => a.Category)
                                                .GroupBy(a => a.CategoryId)
                                                .Select( g => g.OrderBy( a=> Guid.NewGuid()).First())
                                                .Take(3)
                                                .ToListAsync();
            return Ok(_mapper.Map<List<ResultArticleDto>>(values));
        }

        [HttpGet("GetRandomArticle")]
        public async Task<IActionResult> GetRandomArticle()
        {
            var value = await _context.Articles
                .Include(a => a.AppUser)
                .Include(a => a.Category)
                .OrderBy(a => Guid.NewGuid())
                .FirstOrDefaultAsync();

            if (value == null)
                return NotFound();

            return Ok(_mapper.Map<ResultArticleDto>(value));
        }

        [HttpGet("GetSliderArticles")]
        public async Task<IActionResult> GetSliderArticles()
        {
            var values = await _context.Articles.Include(a => a.Category).Where(a => a.IsSlider).Include(x => x.AppUser).ToListAsync();
            return Ok(_mapper.Map<List<ResultArticleDto>>(values));
        }

        [HttpGet("GetRecentArticles")]
        public async Task<IActionResult> GetRecentArticles(){
            var values = await _context.Articles.Include(a => a.Category).Include(x => x.AppUser).OrderByDescending(a => a.CreatedDate).Take(3).ToListAsync();
            return Ok(_mapper.Map<List<ResultArticleDto>>(values));
        }

        [HttpGet("GetAllRecentArticles")]
        public async Task<IActionResult> GetAllRecentArticles(){
            var values = await _context.Articles.Include(a => a.Category).Include(x => x.AppUser).OrderByDescending(a => a.CreatedDate).ToListAsync();
            return Ok(_mapper.Map<List<ResultArticleDto>>(values));
        }

        [HttpGet("GetLastestArticles")]
        public async Task<IActionResult> GetLatestArticles(){
            var values = await _context.Articles.Include(x => x.AppUser)
                                                .OrderByDescending(a => a.CreatedDate)
                                                .FirstOrDefaultAsync();
            return Ok(_mapper.Map<ResultArticleDto>(values));
        }

          [HttpGet("GetLatestArticlesByCategory")]
        public async Task<IActionResult> GetLatestArticlesByCategory(int categoryId){
            var values = await _context.Articles.Include(x => x.AppUser)
                                                .Include(a => a.Category)
                                                .GroupBy(a => a.CategoryId)
                                                .Select(g => g.OrderByDescending(a => a.CreatedDate).First())
                                                .ToListAsync();
            return Ok(_mapper.Map<List<ResultArticleDto>>(values));
        }

        [HttpGet("GetSomeLatestArticlesByCategory")]
        public async Task<IActionResult> GetSomeLatestArticlesByCategory(int categoryId){
            var values = await _context.Articles.Include(x => x.AppUser)
                                                .Include(a => a.Category)
                                                .Where(a => a.CategoryId == categoryId)                                                .OrderByDescending(b => b.CreatedDate)
                                                .Take(3)
                                                .ToListAsync();
            return Ok(_mapper.Map<List<ResultArticleDto>>(values));
        }

        [HttpGet("GetPrevNext/{id}")]
        public async Task<IActionResult> GetPrevNext(int id)
        {
            var current = await _context.Articles.FirstOrDefaultAsync(a => a.ArticleId == id);

            if (current == null)
                return NotFound();

            var result = new PrevNextArticleDto();

            // Önceki: tarihi daha eski olan, en yakın makale
            var prev = await _context.Articles
                .Include(a => a.AppUser)
                .Include(a => a.Category)
                .Where(a => a.CreatedDate < current.CreatedDate
                        || (a.CreatedDate == current.CreatedDate && a.ArticleId < current.ArticleId))
                .OrderByDescending(a => a.CreatedDate)
                .ThenByDescending(a => a.ArticleId)
                .FirstOrDefaultAsync();

            // Sonraki: tarihi daha yeni olan, en yakın makale
            var next = await _context.Articles
                .Include(a => a.AppUser)
                .Include(a => a.Category)
                .Where(a => a.CreatedDate > current.CreatedDate
                        || (a.CreatedDate == current.CreatedDate && a.ArticleId > current.ArticleId))
                .OrderBy(a => a.CreatedDate)
                .ThenBy(a => a.ArticleId)
                .FirstOrDefaultAsync();

            result.Prev = prev == null ? null : _mapper.Map<ResultArticleDto>(prev);
            result.Next = next == null ? null : _mapper.Map<ResultArticleDto>(next);

            return Ok(result);
        }

    }

}