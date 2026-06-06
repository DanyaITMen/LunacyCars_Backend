using System.Collections.Generic;

namespace LunacyCars.Core.Entities
{
    public class ChatRoom : BaseEntity
    {
        public int CarId { get; set; }
        public Car Car { get; set; } = null!;

        public int BuyerId { get; set; }
        public User Buyer { get; set; } = null!;

        public int SellerId { get; set; }
        public User Seller { get; set; } = null!;

        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}