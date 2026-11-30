namespace LunacyCars.Core.Entities
{
    public class Image : BaseEntity
    {
        public string Url { get; set; } = string.Empty; // Шлях до картинки
        public bool IsEvidence { get; set; }
        public bool IsMain { get; set; } // Прапорець для головного фото

        // Зв'язок з автомобілем
        public int CarId { get; set; }
        public Car Car { get; set; } = null!;
    }
}