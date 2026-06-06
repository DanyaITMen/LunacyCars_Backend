using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using LunacyCars.BLL.Interfaces;
using LunacyCars.BLL.DTOs;

namespace LunacyCars.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Метод доступний тільки для залогінених користувачів
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("me")]
        public async Task<ActionResult<UserProfileDto>> GetMyProfile()
        {
            // Витягуємо ID користувача з його JWT-токена
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdString, out int userId))
                return Unauthorized();

            var profile = await _userService.GetProfileAsync(userId);
            return Ok(profile);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            // Витягуємо ID користувача з JWT-токена
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdString, out int userId))
                return Unauthorized();

            // Викликаємо метод сервісу для оновлення даних у БД
            await _userService.UpdateProfileAsync(userId, dto);

            return Ok(new { message = "Профіль успішно оновлено в базі даних" });
        }

        [HttpPost("upgrade")]
        public async Task<IActionResult> UpgradeToPremium()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdString, out int userId))
                return Unauthorized();

            await _userService.UpgradeToPremiumAsync(userId);

            return Ok(new { message = "Статус успішно оновлено до Premium!" });
        }

        // ── ДОДАНО: Ендпоінт для отримання списку користувачів (тільки для Адміна) ──
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<UserProfileDto>>> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        // ── ДОДАНО: Ендпоінт для скасування преміуму (тільки для Адміна) ──
        [HttpPost("{id}/revoke-premium")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RevokePremium(int id)
        {
            await _userService.RevokePremiumAsync(id);
            return Ok(new { message = "Premium-статус успішно скасовано." });
        }
    }
}