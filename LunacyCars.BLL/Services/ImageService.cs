using LunacyCars.BLL.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace LunacyCars.BLL.Services;

public class ImageService(IWebHostEnvironment environment) : IImageService
{
    private string Folder => Path.Combine(environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads");

    public async Task<string> StoreAsync(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (file.Length is <= 0 or > 10485760 || ext is not (".jpg" or ".jpeg" or ".png" or ".webp"))
            throw new ArgumentException("Оберіть JPG, PNG або WEBP розміром до 10 МБ.");
        Directory.CreateDirectory(Folder);
        var name = Guid.NewGuid().ToString("N") + ext;
        var path = Path.Combine(Folder, name);
        try
        {
            await using var stream = new FileStream(path, FileMode.CreateNew);
            await file.CopyToAsync(stream);
            return "/uploads/" + name;
        }
        catch
        {
            File.Delete(path);
            throw;
        }
    }

    public void RemoveFile(string url)
    {
        var name = Path.GetFileName(url);
        if (url == "/uploads/" + name && Guid.TryParse(Path.GetFileNameWithoutExtension(name), out _))
            File.Delete(Path.Combine(Folder, name));
    }
}
