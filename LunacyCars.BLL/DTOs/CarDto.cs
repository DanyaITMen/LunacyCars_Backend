using System.Collections.Generic;

namespace LunacyCars.BLL.DTOs
{
    public class CarDto
    {
        public int Id { get; set; }
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public int Mileage { get; set; }
        public DateOnly? LastServiceDate { get; set; }
        [System.ComponentModel.DataAnnotations.StringLength(2000)]
        public string? ReportedDamage { get; set; }
        public bool IsSold { get; set; }
        public List<PriceEntryDto> PriceHistory { get; set; } = new();
        public string? Description { get; set; }

        public string? VinCode { get; set; }

        public string FuelType { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;

        // Для електромобілів
        public bool IsElectric { get; set; }

        public double? BatteryCapacityKwh { get; set; }
        public int? RangeKm { get; set; }

        public string SellerName { get; set; } = string.Empty;

        public List<ImageDto> Images { get; set; } = new List<ImageDto>();

        public int UserId { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public string OwnerEmail { get; set; } = string.Empty;

        // ── НОВІ ПОЛЯ ДЛЯ PREMIUM-СИСТЕМИ ──

        // Щоб виводити лічильник переглядів власнику
        public int ViewsCount { get; set; }

        // Щоб React знав, чи малювати синю галочку верифікації біля імені продавця
        public bool OwnerIsDealership { get; set; }
        public bool OwnerIsPremium { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}