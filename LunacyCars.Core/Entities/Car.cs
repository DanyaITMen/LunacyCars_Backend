using System.Collections.Generic;

namespace LunacyCars.Core.Entities
{
    public class Car : BaseEntity
    {
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public int Mileage { get; set; }
        public string? VinCode { get; set; }
        public string? Description { get; set; }

        // ── ДОДАНІ НОВІ ПОЛЯ ──
        public string FuelType { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;

        public bool IsElectric { get; set; }
        public double? BatteryCapacityKwh { get; set; }
        public int? RangeKm { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public DateOnly? LastServiceDate { get; set; }
        [System.ComponentModel.DataAnnotations.StringLength(2000)]
        public string? ReportedDamage { get; set; }
        public bool IsSold { get; set; }
        public ICollection<CarPriceEntry> PriceHistory { get; set; } = new List<CarPriceEntry>();

        public int ViewsCount { get; set; } = 0;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Image> Images { get; set; } = new List<Image>();

        public virtual ICollection<User> FavoritedByUsers { get; set; } = new List<User>();
    }
}