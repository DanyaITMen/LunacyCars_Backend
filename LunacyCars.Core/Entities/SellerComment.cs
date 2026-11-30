namespace LunacyCars.Core.Entities;

public class SellerComment : BaseEntity
{
    public int SellerId { get; set; }
    public User Seller { get; set; } = null!;
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public string Text { get; set; } = string.Empty;
}
