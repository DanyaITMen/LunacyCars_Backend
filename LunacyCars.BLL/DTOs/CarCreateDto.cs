namespace LunacyCars.BLL.DTOs
{
    public class CarCreateDto
    {
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public int Mileage { get; set; }
        public string? VinCode { get; set; }
        public DateOnly? LastServiceDate { get; set; }
        [System.ComponentModel.DataAnnotations.StringLength(2000)]
        public string? ReportedDamage { get; set; }
        public string? Description { get; set; }

        // ── ДОДАНІ НОВІ ПОЛЯ ──
        public string FuelType { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;

        public bool IsElectric { get; set; }

        public double? BatteryCapacityKwh { get; set; }
        public int? RangeKm { get; set; }
    }
}