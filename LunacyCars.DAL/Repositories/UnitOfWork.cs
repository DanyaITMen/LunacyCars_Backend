using System.Threading.Tasks;
using LunacyCars.Core.Entities;
using LunacyCars.Core.Interfaces;
using LunacyCars.DAL.Data;

namespace LunacyCars.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        // ЗМІНЕНО: Тип властивості
        public ICarRepository Cars { get; private set; }

        public IRepository<User> Users { get; private set; }
        public IRepository<Order> Orders { get; private set; }
        public IRepository<Image> Images { get; private set; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;

            // ЗМІНЕНО: Створюємо екземпляр саме нашого CarRepository
            Cars = new CarRepository(_context);

            Users = new GenericRepository<User>(_context);
            Orders = new GenericRepository<Order>(_context);
            Images = new GenericRepository<Image>(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}