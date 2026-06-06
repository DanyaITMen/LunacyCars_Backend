using System;
using System.Threading.Tasks;
using LunacyCars.Core.Entities;

namespace LunacyCars.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // ЗМІНЕНО: Тепер тут специфічний ICarRepository, а не базовий
        ICarRepository Cars { get; }

        IRepository<User> Users { get; }
        IRepository<Order> Orders { get; }
        IRepository<Image> Images { get; }

        Task<int> CompleteAsync(); // Збереження всіх змін однією транзакцією
    }
}