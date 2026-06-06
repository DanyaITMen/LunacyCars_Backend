using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using LunacyCars.BLL.Interfaces;
using LunacyCars.BLL.DTOs;

namespace LunacyCars.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // 🔒 Доступ тільки для тих, хто увійшов в акаунт 
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        // Допоміжний метод, щоб безпечно дістати ID юзера з його JWT-токена
        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        // 1. Отримати список всіх діалогів (для вкладки "Повідомлення" в профілі)
        [HttpGet("rooms")]
        public async Task<IActionResult> GetMyRooms()
        {
            var userId = GetCurrentUserId();
            var rooms = await _chatService.GetUserChatRoomsAsync(userId);
            return Ok(rooms);
        }

        // 2. Отримати всю історію повідомлень конкретного чату
        [HttpGet("rooms/{roomId}/messages")]
        public async Task<IActionResult> GetMessages(int roomId)
        {
            try
            {
                var userId = GetCurrentUserId();
                var messages = await _chatService.GetChatMessagesAsync(roomId, userId);
                return Ok(messages);
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 3. Відправити нове повідомлення (з профілю або зі сторінки авто)
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDto dto)
        {
            try
            {
                var userId = GetCurrentUserId();
                var message = await _chatService.SendMessageAsync(userId, dto);
                return Ok(message);
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}