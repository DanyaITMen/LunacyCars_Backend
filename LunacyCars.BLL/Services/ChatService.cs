using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LunacyCars.DAL.Data;
using LunacyCars.Core.Entities;
using LunacyCars.BLL.Interfaces;
using LunacyCars.BLL.DTOs;

namespace LunacyCars.BLL.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext _context;

        public ChatService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ChatRoomDto>> GetUserChatRoomsAsync(int userId)
        {
            // Шукаємо всі чати, де юзер або покупець, або продавець
            var rooms = await _context.ChatRooms
                .Include(c => c.Car).ThenInclude(c => c.Images)
                .Include(c => c.Buyer)
                .Include(c => c.Seller)
                .Include(c => c.Messages)
                .Where(r => r.BuyerId == userId || r.SellerId == userId)
                .ToListAsync();

            var dtos = new List<ChatRoomDto>();

            foreach (var room in rooms)
            {
                var lastMessage = room.Messages.OrderByDescending(m => m.CreatedAt).FirstOrDefault();

                // Визначаємо, хто для нас співрозмовник у цьому чаті
                var isBuyer = room.BuyerId == userId;
                var interlocutor = isBuyer ? room.Seller : room.Buyer;

                dtos.Add(new ChatRoomDto
                {
                    Id = room.Id,
                    CarId = room.CarId,
                    CarTitle = $"{room.Car.Make} {room.Car.Model} ({room.Car.Year})",
                    CarImageUrl = room.Car.Images.FirstOrDefault()?.Url ?? "",
                    InterlocutorId = interlocutor.Id,
                    InterlocutorName = interlocutor.Name,
                    LastMessageText = lastMessage?.Text ?? "Немає повідомлень",
                    LastMessageTime = lastMessage?.CreatedAt
                });
            }

            // Сортуємо: чати з найновішими повідомленнями зверху
            return dtos.OrderByDescending(d => d.LastMessageTime);
        }

        public async Task<IEnumerable<MessageDto>> GetChatMessagesAsync(int chatRoomId, int userId)
        {
            var room = await _context.ChatRooms
                .Include(r => r.Messages).ThenInclude(m => m.Sender)
                .FirstOrDefaultAsync(r => r.Id == chatRoomId);

            if (room == null || (room.BuyerId != userId && room.SellerId != userId))
                throw new Exception("Чат не знайдено або доступ заборонено.");

            return room.Messages.OrderBy(m => m.CreatedAt).Select(m => new MessageDto
            {
                Id = m.Id,
                ChatRoomId = m.ChatRoomId,
                SenderId = m.SenderId,
                SenderName = m.Sender.Name,
                Text = m.Text,
                CreatedAt = m.CreatedAt
            });
        }

        public async Task<MessageDto> SendMessageAsync(int senderId, SendMessageDto dto)
        {
            ChatRoom room = null;

            // 1. Якщо ми відповідаємо у вже існуючому чаті
            if (dto.ChatRoomId.HasValue)
            {
                room = await _context.ChatRooms.FirstOrDefaultAsync(r => r.Id == dto.ChatRoomId && (r.BuyerId == senderId || r.SellerId == senderId));
                if (room == null) throw new Exception("Чат не знайдено або доступ заборонено.");
            }
            // 2. Якщо ми пишемо вперше зі сторінки автомобіля
            else if (dto.CarId.HasValue)
            {
                var car = await _context.Cars.FindAsync(dto.CarId);
                if (car == null) throw new Exception("Авто не знайдено");

                // Перевіряємо, чи вже є чат між цим покупцем і цим авто
                room = await _context.ChatRooms
                    .FirstOrDefaultAsync(r => r.CarId == dto.CarId && r.BuyerId == senderId);

                if (room == null && car.IsSold) throw new Exception("Авто вже продано.");

                // Якщо немає — створюємо нову кімнату
                if (room == null)
                {
                    room = new ChatRoom
                    {
                        CarId = car.Id,
                        BuyerId = senderId,
                        SellerId = car.UserId // Власник авто стає продавцем
                    };
                    _context.ChatRooms.Add(room);
                    await _context.SaveChangesAsync(); // Зберігаємо, щоб отримати room.Id
                }
            }
            else
            {
                throw new Exception("Необхідно вказати CarId або ChatRoomId");
            }

            // Створюємо саме повідомлення
            var message = new Message
            {
                ChatRoomId = room.Id,
                SenderId = senderId,
                Text = dto.Text,
                CreatedAt = DateTime.UtcNow
            };

            var recipient = senderId == room.BuyerId ? room.SellerId : room.BuyerId;
            if (recipient != senderId) _context.Notices.Add(new MarketNotice { Kind = "chat", UserId = recipient,
                TargetId = room.Id, CarId = room.CarId, Text = $"Нове повідомлення щодо оголошення №{room.CarId}" });
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            // Підтягуємо ім'я відправника для гарної відповіді
            var sender = await _context.Users.FindAsync(senderId);

            return new MessageDto
            {
                Id = message.Id,
                ChatRoomId = message.ChatRoomId,
                SenderId = message.SenderId,
                SenderName = sender?.Name ?? "User",
                Text = message.Text,
                CreatedAt = message.CreatedAt
            };
        }
    }
}