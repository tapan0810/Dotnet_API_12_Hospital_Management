using Dotnet_API_12_.Entities.Dtos.UserDtos;
using Dotnet_API_12_.Entities.Models;
using Dotnet_API_12_.Services.AuthServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Dotnet_API_12_.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<ActionResult<string>> login(loginDto request)
        {
            var token = await authService.Login(request);
            if(token is null)
            {
                return BadRequest("Invalid Credentials!");
            }
            return Ok(token);
        }

        [HttpPost("Register")]
        public async Task<ActionResult<User>> Register(RegisterDto request)
        {
            var user = await authService.Register(request);

            if (user is null)
                return BadRequest("UserName already exist!");

            return Ok(user);
        }
    }
}
