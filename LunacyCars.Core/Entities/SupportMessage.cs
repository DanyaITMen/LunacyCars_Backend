namespace LunacyCars.Core.Entities;

public class SupportMessage : BaseEntity
{
    public int CustomerId { get; set; }
    public User Customer { get; set; } = null!;
    public int SenderId { get; set; }
    public User Sender { get; set; } = null!;
    public string Text { get; set; } = string.Empty;
}
