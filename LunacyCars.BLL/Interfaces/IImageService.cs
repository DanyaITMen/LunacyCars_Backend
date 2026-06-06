using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using LunacyCars.BLL.DTOs;

namespace LunacyCars.BLL.Interfaces
{
    public interface IImageService
    {
        Task<ImageDto> UploadImageAsync(int carId, IFormFile file, bool isMain);
    }
}