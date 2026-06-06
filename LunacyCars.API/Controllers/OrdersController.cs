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
    [Authorize] // Заявки можуть залишати тільки авторизовані юзери
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] OrderCreateDto dto)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int buyerId)) return Unauthorized();

            var result = await _orderService.CreateOrderAsync(dto, buyerId);
            return Ok(result);
        }

        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetMyOrders()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int buyerId)) return Unauthorized();

            var result = await _orderService.GetMyOrdersAsync(buyerId);
            return Ok(result);
        }
    }
}