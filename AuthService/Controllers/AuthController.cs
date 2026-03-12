using AuthService.Application;
using AuthService.Domain.Entities;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthServices _service;

        public AuthController(AuthServices service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            await _service.Register(user);
            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(User request)
        {
            var token = await _service.Login(
                request.Username,
                request.PasswordHash);

            return Ok(new { token });
        }
    }
}
