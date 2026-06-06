using System.Collections.Generic;
using System.Threading.Tasks;
using LunacyCars.Core.Entities;

namespace LunacyCars.Core.Interfaces
{
    // Наслідуємо базовий інтерфейс, але додаємо свій унікальний метод
    public interface ICarRepository : IRepository<Car>
    {
        Task<IEnumerable<Car>> GetFilteredCarsAsync(CarFilterParams filter);
    }
}