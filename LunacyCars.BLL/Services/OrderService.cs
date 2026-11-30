using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LunacyCars.BLL.DTOs;
using LunacyCars.BLL.Interfaces;
using LunacyCars.Core.Entities;
using LunacyCars.Core.Interfaces;

namespace LunacyCars.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<OrderDto> CreateOrderAsync(OrderCreateDto dto, int buyerId)
        {
            // Перевіряємо, чи існує взагалі така машина
            var car = await _unitOfWork.Cars.GetByIdAsync(dto.CarId);
            if (car == null || car.IsSold) throw new Exception("Автомобіль не знайдено");

            var order = _mapper.Map<Order>(dto);
            order.BuyerId = buyerId;
            order.CreatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<OrderDto>(order);
        }

        public async Task<IEnumerable<OrderDto>> GetMyOrdersAsync(int buyerId)
        {
            // Дістаємо всі заявки поточного юзера + підтягуємо інформацію про авто та покупця
            var orders = await _unitOfWork.Orders.GetAllAsync(
                o => o.Buyer,
                o => o.Car);

            // Фільтруємо ті, що належать саме цьому покупцю 
            // (в ідеалі це робити в репозиторії через Where, але для курсової так теж ок)
            var myOrders = new List<Order>();
            foreach (var o in orders)
            {
                if (o.BuyerId == buyerId) myOrders.Add(o);
            }

            return _mapper.Map<IEnumerable<OrderDto>>(myOrders);
        }
    }
}