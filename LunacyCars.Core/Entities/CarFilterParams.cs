namespace LunacyCars.Core.Entities
{
    public class CarFilterParams
    {
        public string? Make { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinYear { get; set; }
        public int? MaxYear { get; set; }

        public int? UserId { get; set; }

        public int? FavoritedByUserId { get; set; }
    }
}