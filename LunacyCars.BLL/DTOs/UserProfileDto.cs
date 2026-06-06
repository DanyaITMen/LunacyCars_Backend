namespace LunacyCars.BLL.DTOs
{
    public class UserProfileDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        // ── НОВЕ ПОЛЕ ДЛЯ PREMIUM-СИСТЕМИ ──

        // Щоб React розумів, що це VIP-юзер, відкрив йому аналітику і не блокував додавання >5 авто
        public bool IsPremium { get; set; }

        public int CarsCount { get; set; }
    }
}