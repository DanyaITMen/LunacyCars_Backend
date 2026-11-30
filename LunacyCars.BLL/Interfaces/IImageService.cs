using Microsoft.AspNetCore.Http;

namespace LunacyCars.BLL.Interfaces;

public interface IImageService
{
    Task<string> StoreAsync(IFormFile file);
    void RemoveFile(string url);
}
