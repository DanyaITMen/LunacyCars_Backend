using System.ComponentModel.DataAnnotations;

namespace LunacyCars.Core.Entities;

public class MarketNotice : BaseEntity
{
    public int UserId { get; set; }
    public string Kind { get; set; } = "";
    public string Text { get; set; } = "";
    public int TargetId { get; set; }
    public int? CarId { get; set; }
    public Car? Car { get; set; }
    public bool IsRead { get; set; }
}

public class SellerFollow
{
    public int UserId { get; set; }
    public int SellerId { get; set; }
}

public record SearchCriteria(string? Brand, string? Model, decimal? PriceMin, decimal? PriceMax,
    int? YearMin, int? YearMax, string? Fuel, string? Trans, string? Query, string? Tab)
{
    public bool Matches(Car car)
    {
        var fuel = string.IsNullOrEmpty(car.FuelType) ? (car.IsElectric ? "Електро" : "Бензин") : car.FuelType;
        var region = string.IsNullOrEmpty(car.Region) ? "Київ" : car.Region;
        var trans = string.IsNullOrEmpty(car.Transmission) ? "Автомат" : car.Transmission;
        bool Contains(string value, string? term) => string.IsNullOrEmpty(term) || value.Contains(term, StringComparison.OrdinalIgnoreCase);
        return (string.IsNullOrEmpty(Brand) || Brand == car.Make || Brand == "Mercedes" && car.Make == "Mercedes-Benz")
            && Contains(car.Model, Model) && !(car.Price < PriceMin || car.Price > PriceMax || car.Year < YearMin || car.Year > YearMax)
            && (string.IsNullOrEmpty(Fuel) || fuel == Fuel) && (string.IsNullOrEmpty(Trans) || trans == Trans)
            && (Contains(car.Make, Query) || Contains(car.Model, Query) || Contains(region, Query))
            && (Tab != "Нові" || car.Mileage <= 1000) && (Tab != "З пробігом" || car.Mileage > 1000)
            && (Tab != "Електро" || fuel == "Електро");
    }
}

public class SavedSearch : BaseEntity
{
    public int UserId { get; set; }
    [MaxLength(64)] public string FilterKey { get; set; } = "";
    public string CriteriaJson { get; set; } = "";
}

public class ContentReport : BaseEntity
{
    public int ReporterId { get; set; }
    public int OwnerId { get; set; }
    public int TargetId { get; set; }
    [MaxLength(16)] public string Kind { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Reason { get; set; } = "";
    public string Path { get; set; } = "";
    public string? Resolution { get; set; }
}
