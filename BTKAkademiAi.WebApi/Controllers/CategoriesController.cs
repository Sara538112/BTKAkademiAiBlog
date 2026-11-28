using Microsoft.EntityFrameworkCore;
using BTKAkademiAi.WebApi.Data;
using BTKAkademiAi.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;


namespace BTKAkademiAi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly BlogAiContext _context;

        public CategoriesController(BlogAiContext context)
        {
            _context = context;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            return await _context.Categories.ToListAsync();
        }

        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return category;
        }

        [HttpPost]
        public async Task<ActionResult<Category>> CreateCategory(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategory), new { id = category.categoryId }, category);
        }

        [HttpPut]
        public async Task <ActionResult<Category>> UpdateCategory(int id, Category category)
        {
            var value = await _context.Categories.FindAsync(id);
            if (value == null)
            { 
                return NotFound();
            }
            _context.Entry(value).CurrentValues.SetValues(category);
            await _context.SaveChangesAsync();
            return value;

        }

        [HttpDelete]
        public async Task<ActionResult<Category>> DeleteCategory(int id){
            var value= await _context.Categories.FindAsync(id);
            if(value==null){
                return NotFound();
            }
            _context.Categories.Remove(value);
            await _context.SaveChangesAsync();
            return Ok("Category deleted successfully");
        }

        [HttpGet("ByCategory/{categoryId}")]
        public async Task<IActionResult> GetArticlesByCategory(int categoryId)
        {
            var values = await _context.Articles
                .Where(a => a.CategoryId == categoryId)
                .Select(a => new
                {
                    a.ArticleId,
                    a.Title,
                    a.CoverImageUrl,
                    a.MainImageUrl,
                    a.Content,
                    a.CreatedDate,
                    a.CategoryId,
                    CategoryName = a.Category.categoryName,
                    a.IsSlider,
                    AppUserName = a.AppUser != null ? a.AppUser.Name : null,
                    AppUserSurname = a.AppUser != null ? a.AppUser.Surname : null,
                    AppUserImageUrl = a.AppUser != null ? a.AppUser.ImageUrl : null
                })
                .ToListAsync();

            return Ok(values);
        }

       [HttpGet("CategoryArticleCounts")]
        public async Task<IActionResult> GetCategoryArticleCounts()
        {
            var values = await _context.Categories
                .Select(c => new
                {
                    CategoryId = c.categoryId,
                    CategoryName = c.categoryName,
                    ArticleCount = _context.Articles
                        .Count(a => a.CategoryId == c.categoryId)
                })
                .ToListAsync();

            return Ok(values);
        }

        [HttpGet("id")]
        public async Task<ActionResult<Category>> GetSomeCategories()
        {
            var category = await _context.Categories.Take(3).ToListAsync();

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }
    }
}