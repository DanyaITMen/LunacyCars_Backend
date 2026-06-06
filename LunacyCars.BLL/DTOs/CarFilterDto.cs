namespace LunacyCars.BLL.DTOs
{
    // Цей клас буде приймати параметри з URL (наприклад: ?Make=BMW&MinPrice=10000)
    public class CarFilterDto
    {
        public string? Make { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinYear { get; set; }
        public int? MaxYear { get; set; }

        public int? FavoritedByUserId { get; set; }
    }
}