using System.Collections.Generic;
using LunacyCars.Core.Enums;

namespace LunacyCars.Core.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public bool IsDealership { get; set; }
        public bool IsBlocked { get; set; }
        public bool IsPremium { get; set; } = false;

        // Тут зберігаємо захешований пароль
        public string PasswordHash { get; set; } = string.Empty;

        public UserRole Role { get; set; } = UserRole.User;

        // Зв'язок: Один користувач може мати багато оголошень (авто)
        public ICollection<Car> Cars { get; set; } = new List<Car>();

        // Зв'язок: Один користувач може залишати багато заявок на покупку
        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public virtual ICollection<Car> FavoriteCars { get; set; } = new List<Car>();

    }
}