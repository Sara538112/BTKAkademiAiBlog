using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BTKAkademiAi.WebApi.Models;
using BTKAkademiAi.WebApi.Dtos.LoginDtos;

namespace BTKAkademi.WebApi.Controllers{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly SignInManager<AppUser> _signInManager;

        public LoginController(SignInManager<AppUser> signInManager)
        {
            _signInManager = signInManager;
        }
        [HttpPost ]
        public async Task<IActionResult> UserLogin(UserLoginDto userLoginDto)
        {
           var result = await _signInManager.PasswordSignInAsync(userLoginDto.UserName , userLoginDto.Password ,false , false);
            if (result.Succeeded)
            {
                return Ok("SignIn Succeeded");
            }else return Ok("SignIn Faild");
        }

    }
}