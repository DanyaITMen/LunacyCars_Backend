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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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