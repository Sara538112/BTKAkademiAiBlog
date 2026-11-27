
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using BTKAkademiAi.WebApi.Models;
using BTKAkademiAi.WebApi.Dtos.UserDtos;

namespace BTKAkademiAi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WritersController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public WritersController(
            UserManager<AppUser> userManager,
            IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetWriters()
        {
            var users = await _userManager.Users.ToListAsync();

            var writers = _mapper.Map<List<ResultUserDto>>(users);

            return Ok(writers);
        }
    }
}
