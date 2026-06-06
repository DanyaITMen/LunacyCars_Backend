using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;
using LunacyCars.BLL.DTOs;
using LunacyCars.BLL.Interfaces;
using LunacyCars.Core.Entities;
using LunacyCars.Core.Interfaces;

namespace LunacyCars.BLL.Services
{
    public class ImageService : IImageService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _environment; // Дозволяє отримати шлях до папки wwwroot

        public ImageService(IUnitOfWork unitOfWork, IWebHostEnvironment environment)
        {
            _unitOfWork = unitOfWork;
            _environment = environment;
        }

        public async Task<ImageDto> UploadImageAsync(int carId, IFormFile file, bool isMain)
        {
            // 1. Перевірка, чи файл не порожній
            if (file == null || file.Length == 0)
                throw new Exception("Файл не знайдено або він порожній");

            // 2. Створюємо шлях до папки wwwroot/uploads
            var webRootPath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadsFolder = Path.Combine(webRootPath, "uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // 3. Генеруємо унікальне ім'я (щоб дві машини з фото 1.jpg не перетерли одна одну)
            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // 4. Зберігаємо фізичний файл на диск
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // 5. Записуємо інформацію в Базу Даних
            var image = new Image
            {
                CarId = carId,
                Url = "/uploads/" + uniqueFileName, // Відносний шлях для фронтенду
                IsMain = isMain
            };

            await _unitOfWork.Images.AddAsync(image);
            await _unitOfWork.CompleteAsync();

            return new ImageDto { Id = image.Id, Url = image.Url, IsMain = image.IsMain };
        }
    }
}