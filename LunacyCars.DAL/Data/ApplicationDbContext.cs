using Microsoft.EntityFrameworkCore;
using LunacyCars.Core.Entities;

namespace LunacyCars.DAL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Це наші майбутні таблиці
        public DbSet<User> Users { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Order> Orders { get; set; }

        // ── ДОДАНО ТАБЛИЦІ ДЛЯ ЧАТУ ──
        public DbSet<ChatRoom> ChatRooms { get; set; }
        public DbSet<Message> Messages { get; set; }

        public DbSet<SellerComment> SellerComments => Set<SellerComment>();
        public DbSet<SupportMessage> SupportMessages { get; set; }

        public DbSet<ForumPost> Posts => Set<ForumPost>();
        public DbSet<CarCollection> Collections => Set<CarCollection>();

        public DbSet<MarketNotice> Notices => Set<MarketNotice>();
        public DbSet<SellerFollow> Follows => Set<SellerFollow>();
        public DbSet<SavedSearch> Searches => Set<SavedSearch>();
        public DbSet<ContentReport> Reports => Set<ContentReport>();

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<Car>().ToList())
            {
                var price = entry.Property(c => c.Price);
                var car = entry.Entity;
                if (entry.State == EntityState.Added)
                {
                    var recipients = (await Follows.Where(f => f.SellerId == car.UserId)
                        .Select(f => f.UserId).ToListAsync(cancellationToken)).ToHashSet();
                    var searches = await Searches.AsNoTracking().Where(s => s.UserId != car.UserId)
                        .Select(s => new { s.UserId, s.CriteriaJson }).ToListAsync(cancellationToken);
                    foreach (var search in searches)
                        if (System.Text.Json.JsonSerializer.Deserialize<SearchCriteria>(search.CriteriaJson)!.Matches(car))
                            recipients.Add(search.UserId);
                    foreach (var recipient in recipients)
                        Notices.Add(new MarketNotice { UserId = recipient, Kind = "listing", Car = car,
                            Text = $"Нове авто за вашою підпискою: {car.Make} {car.Model}" });
                }
                if (entry.State == EntityState.Modified && price.CurrentValue < price.OriginalValue && !car.IsSold)
                {
                    var recipients = await Cars.Where(c => c.Id == car.Id).SelectMany(c => c.FavoritedByUsers)
                        .Where(u => u.Id != car.UserId).Select(u => u.Id).ToListAsync(cancellationToken);
                    foreach (var recipient in recipients)
                        Notices.Add(new MarketNotice { UserId = recipient, Kind = "price", Car = car,
                            Text = $"{car.Make} {car.Model}: ціна знизилася з {price.OriginalValue:N0} до {car.Price:N0} ₴" });
                }
                if (entry.State == EntityState.Added ||
                    (entry.State == EntityState.Modified && price.OriginalValue != price.CurrentValue))
                    entry.Entity.PriceHistory.Add(new CarPriceEntry { Price = price.CurrentValue });
            }
            return await base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<PostLike>().HasKey(l=>new {l.ForumPostId,l.UserId});
            modelBuilder.Entity<PostLike>().HasOne<User>().WithMany().HasForeignKey(l=>l.UserId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PostReply>().HasOne(r=>r.Author).WithMany().HasForeignKey(r=>r.AuthorId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PostReply>().HasOne<PostReply>().WithMany().HasForeignKey(r=>r.ParentId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<CollectionCar>().HasKey(i=>new {i.CarCollectionId,i.CarId});
            modelBuilder.Entity<CarCollection>().HasOne(c=>c.Author).WithMany().HasForeignKey(c=>c.AuthorId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<SellerFollow>().HasKey(f => new { f.UserId, f.SellerId });
            modelBuilder.Entity<SavedSearch>().HasIndex(s => new { s.UserId, s.FilterKey }).IsUnique();
            modelBuilder.Entity<MarketNotice>().HasIndex(n => new { n.UserId, n.IsRead, n.Id });
            modelBuilder.Entity<MarketNotice>().HasOne(n => n.Car).WithMany().HasForeignKey(n => n.CarId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ContentReport>().HasIndex(r => new { r.ReporterId, r.Kind, r.TargetId })
                .IsUnique().HasFilter("[Resolution] IS NULL");
            modelBuilder.Entity<Car>().HasMany(c => c.PriceHistory).WithOne().HasForeignKey(p => p.CarId);
            modelBuilder.Entity<Car>().Property(c => c.Price).HasPrecision(18, 2).IsConcurrencyToken();
            modelBuilder.Entity<CarPriceEntry>().Property(p => p.Price).HasPrecision(18, 2);

            modelBuilder.Entity<SellerComment>(entity =>
            {
                entity.HasOne(c => c.Seller).WithMany().HasForeignKey(c => c.SellerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(c => c.Author).WithMany().HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Restrict);
                entity.Property(c => c.Text).HasMaxLength(2000);
                entity.HasIndex(c => new { c.SellerId, c.Id });
            });

            modelBuilder.Entity<SupportMessage>(entity =>
            {
                entity.HasOne(m => m.Customer).WithMany().HasForeignKey(m => m.CustomerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(m => m.Sender).WithMany().HasForeignKey(m => m.SenderId).OnDelete(DeleteBehavior.Restrict);
                entity.Property(m => m.Text).HasMaxLength(2000);
                entity.HasIndex(m => new { m.CustomerId, m.Id });
            });

            // ── 1. ВИРІШЕННЯ ПОМИЛКИ: Явно вказуємо зв'язок "Власник -> Авто" ──
            modelBuilder.Entity<Car>()
                .HasOne(c => c.User)      // У машини є один власник (User)
                .WithMany(u => u.Cars)                // Власник може мати багато машин
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict); // Забороняємо видаляти юзера, якщо в нього є авто (або зміни на Cascade, якщо хочеш щоб авто видалялись разом з юзером)

            // ── 2. Зв'язок "Багато-до-багатьох" для Обраного (Favorites) ──
            modelBuilder.Entity<Car>()
                .HasMany(c => c.FavoritedByUsers)
                .WithMany(u => u.FavoriteCars)
                .UsingEntity(j => j.ToTable("UserFavoriteCars"));

            // ── 3. Ваші існуючі налаштування для заявок (Orders) ──
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Car)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CarId)
                .OnDelete(DeleteBehavior.Cascade); // При видаленні авто видаляються і заявки

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Buyer)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.BuyerId)
                .OnDelete(DeleteBehavior.Restrict); // Забороняємо видаляти юзера, якщо є активні заявки

            // ── НАЛАШТУВАННЯ ЧАТУ ──
            modelBuilder.Entity<ChatRoom>()
                .HasOne(c => c.Buyer)
                .WithMany()
                .HasForeignKey(c => c.BuyerId)
                .OnDelete(DeleteBehavior.Restrict); // Забороняємо видаляти юзера, якщо є чат

            modelBuilder.Entity<ChatRoom>()
                .HasOne(c => c.Seller)
                .WithMany()
                .HasForeignKey(c => c.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}