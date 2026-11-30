using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using LunacyCars.BLL.DTOs;
using LunacyCars.BLL.Interfaces;

namespace LunacyCars.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
        {
            // Оскільки у нас є глобальний обробник помилок (ExceptionHandlingMiddleware),
            // нам більше не треба писати try-catch у кожному контролері!
            var result = await _authService.RegisterAsync(dto);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
        {
            try { return Ok(await _authService.LoginAsync(dto)); }
            catch (UnauthorizedAccessException) { return StatusCode(403, new { message = "Акаунт заблоковано." }); }
        }
    }
}