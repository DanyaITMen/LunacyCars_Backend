namespace LunacyCars.Core.Entities;

public class CarPriceEntry
{
    public int Id { get; set; }
    public int CarId { get; set; }
    public decimal Price { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
}
