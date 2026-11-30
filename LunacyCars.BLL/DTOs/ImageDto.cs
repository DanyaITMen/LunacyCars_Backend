namespace LunacyCars.BLL.DTOs
{
    public class ImageDto
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public bool IsEvidence { get; set; }
        public bool IsMain { get; set; }
    }
}