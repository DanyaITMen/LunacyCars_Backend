using System.Collections.Generic;
using System.Threading.Tasks;
using LunacyCars.BLL.DTOs;

namespace LunacyCars.BLL.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(OrderCreateDto dto, int buyerId);
        Task<IEnumerable<OrderDto>> GetMyOrdersAsync(int buyerId); // Щоб покупець бачив свої заявки
    }
}