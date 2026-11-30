namespace LunacyCars.Core.Entities;

public class ForumPost : BaseEntity
{
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public string Category { get; set; } = "";
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public List<PostLike> Likes { get; set; } = new();
    public List<PostReply> Replies { get; set; } = new();
}
public class PostLike
{
    public int ForumPostId { get; set; }
    public int UserId { get; set; }
}
public class PostReply : BaseEntity
{
    public int ForumPostId { get; set; }
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public int? ParentId { get; set; }
    public string Body { get; set; } = "";
}
public class CarCollection : BaseEntity
{
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public string Title { get; set; } = "";
    public bool OnHome { get; set; }
    public List<CollectionCar> Items { get; set; } = new();
}
public class CollectionCar
{
    public int CarCollectionId { get; set; }
    public int CarId { get; set; }
    public Car Car { get; set; } = null!;
    public int Position { get; set; }
}
