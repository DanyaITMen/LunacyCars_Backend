using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LunacyCars.Core.Entities;
using LunacyCars.Core.Interfaces;
using LunacyCars.DAL.Data;

namespace LunacyCars.DAL.Repositories
{
    public class CarRepository : GenericRepository<Car>, ICarRepository
    {
        public CarRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Car>> GetFilteredCarsAsync(CarFilterParams filter)
        {
            // ОНОВЛЕНО: підтягуємо і картинки, і власника (User), щоб бачити його контакти та IsPremium!
            IQueryable<Car> query = dbSet.Include(c => c.Images).Include(c => c.User);

            // ДОДАНО: фільтр по власнику (для сторінки "Мій профіль")
            if (filter.UserId.HasValue)
                query = query.Where(c => c.UserId == filter.UserId.Value);

            // Динамічно додаємо інші фільтри
            if (!string.IsNullOrEmpty(filter.Make))
                query = query.Where(c => c.Make.Contains(filter.Make));

            if (filter.MinPrice.HasValue)
                query = query.Where(c => c.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(c => c.Price <= filter.MaxPrice.Value);

            if (filter.MinYear.HasValue)
                query = query.Where(c => c.Year >= filter.MinYear.Value);

            if (filter.MaxYear.HasValue)
                query = query.Where(c => c.Year <= filter.MaxYear.Value);

            if (filter.FavoritedByUserId.HasValue)
            {
                query = query.Where(c => c.FavoritedByUsers.Any(u => u.Id == filter.FavoritedByUserId.Value));
            }

            // ── ДОДАНО: Сортування ТОП-видачі на рівні Бази Даних! ──
            // Спочатку показуємо машини від Premium-користувачів, а потім всі інші за спаданням Id (найновіші)
            query = query
                .OrderByDescending(c => c.User != null && c.User.IsPremium)
                .ThenByDescending(c => c.Id);

            return await query.ToListAsync();
        }
    }
}