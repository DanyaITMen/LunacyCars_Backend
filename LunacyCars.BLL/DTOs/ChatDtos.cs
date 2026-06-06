using System;

namespace LunacyCars.BLL.DTOs
{
    // Те, що ми відправляємо з React на бекенд, коли пишемо повідомлення
    public class SendMessageDto
    {
        public int? CarId { get; set; }      // Передаємо, коли пишемо вперше зі сторінки авто
        public int? ChatRoomId { get; set; } // Передаємо, коли відповідаємо у вже існуючому чаті
        public string Text { get; set; } = string.Empty;
    }

    // Те, що бекенд повертає для одного повідомлення
    public class MessageDto
    {
        public int Id { get; set; }
        public int ChatRoomId { get; set; }
        public int SenderId { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    // Те, що бекенд повертає для списку чатів у профілі
    public class ChatRoomDto
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public string CarTitle { get; set; } = string.Empty;
        public string CarImageUrl { get; set; } = string.Empty;

        public int InterlocutorId { get; set; } // ID співрозмовника (щоб знати, з ким говоримо)
        public string InterlocutorName { get; set; } = string.Empty;

        public string LastMessageText { get; set; } = string.Empty;
        public DateTime? LastMessageTime { get; set; }
    }
}