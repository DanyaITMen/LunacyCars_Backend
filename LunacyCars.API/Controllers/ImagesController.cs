using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using LunacyCars.BLL.Interfaces;
using LunacyCars.BLL.DTOs;

namespace LunacyCars.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Завантажувати фото можуть лише ті, хто увійшов в систему
    public class ImagesController : ControllerBase
    {
        private readonly IImageService _imageService;

        public ImagesController(IImageService imageService)
        {
            _imageService = imageService;
        }

        // POST: api/Images/5?isMain=true
        [HttpPost("{carId}")]
        public async Task<ActionResult<ImageDto>> UploadImage(int carId, IFormFile file, [FromQuery] bool isMain = false)
        {
            var result = await _imageService.UploadImageAsync(carId, file, isMain);
            return Ok(result);
        }
    }
}