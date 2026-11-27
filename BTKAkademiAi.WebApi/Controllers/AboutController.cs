using Microsoft.EntityFrameworkCore;
using BTKAkademiAi.WebApi.Data;
using BTKAkademiAi.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using AutoMapper;
using BTKAkademiAi.WebApi.Dtos.UserDtos;
using BTKAkademiAi.WebApi.Dtos.AboutDtos;

namespace BTKAkademiAi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutController : ControllerBase
    {
        private readonly BlogAiContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public AboutController(BlogAiContext context , UserManager<AppUser> userManager,
            IMapper mapper)
        {
            _context = context;
            _userManager = userManager;
            _mapper = mapper;
        }

         [HttpGet]
        public async Task<IActionResult> GetAboutInfo()
        {
            var articleCount = await _context.Articles.CountAsync();

            var categoryCount = await _context.Categories.CountAsync();

            var users = await _userManager.Users.ToListAsync();

            var writers = _mapper.Map<List<ResultUserDto>>(users);

            var result = new ResultAboutDto
                {
                    ArticleCount = articleCount,
                    CategoryCount = categoryCount,
                    Writers = writers
                };

                return Ok(result);
        }

    }

}