using System;

namespace LunacyCars.BLL.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public int CarId { get; set; }
        public string CarMake { get; set; } = string.Empty; // AutoMapper сам дістане це з Car.Make
        public string CarModel { get; set; } = string.Empty;

        public int BuyerId { get; set; }
        public string BuyerName { get; set; } = string.Empty;
    }
}