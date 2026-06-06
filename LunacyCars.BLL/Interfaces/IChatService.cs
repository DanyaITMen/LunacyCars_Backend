using System.Collections.Generic;
using System.Threading.Tasks;
using LunacyCars.BLL.DTOs;

namespace LunacyCars.BLL.Interfaces
{
    public interface IChatService
    {
        Task<IEnumerable<ChatRoomDto>> GetUserChatRoomsAsync(int userId);
        Task<IEnumerable<MessageDto>> GetChatMessagesAsync(int chatRoomId, int userId);
        Task<MessageDto> SendMessageAsync(int senderId, SendMessageDto dto);
    }
}