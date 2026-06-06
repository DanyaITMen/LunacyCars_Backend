namespace LunacyCars.BLL.DTOs
{
    public class CarUpdateDto
    {
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public int Mileage { get; set; }
        public string? VinCode { get; set; }
        public string? Description { get; set; }
        public bool IsElectric { get; set; }
        public int? RangeKm { get; set; }

        // ── ДОДАНІ ПОЛЯ ДЛЯ РЕДАГУВАННЯ ──
        public string Region { get; set; } = string.Empty;
        public string FuelType { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;
        public double? BatteryCapacityKwh { get; set; }
    }
}