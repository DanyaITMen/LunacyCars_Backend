namespace LunacyCars.Core.Entities
{
    public class Order : BaseEntity
    {
        public string Message { get; set; } = string.Empty; // Текст повідомлення продавцю

        // Зв'язок: На яке авто ця заявка?
        public int CarId { get; set; }
        public Car Car { get; set; } = null!;

        // Зв'язок: Хто хоче купити? (Покупець)
        public int BuyerId { get; set; }
        public User Buyer { get; set; } = null!;
    }
}