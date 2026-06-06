using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using LunacyCars.BLL.Interfaces;
using LunacyCars.BLL.DTOs;

namespace LunacyCars.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase
    {
        private readonly ICarService _carService;
        private readonly IImageService _imageService;
        private readonly IUserService _userService;

        public CarsController(ICarService carService, IImageService imageService, IUserService userService)
        {
            _carService = carService;
            _imageService = imageService;
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarDto>>> GetCars([FromQuery] CarFilterDto filter)
        {
            var cars = await _carService.GetAllCarsAsync(filter);
            return Ok(cars);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CarDto>> GetCar(int id)
        {
            var car = await _carService.GetCarByIdAsync(id);
            if (car == null) return NotFound("Авто не знайдено");
            return Ok(car);
        }

        [HttpGet("my")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<CarDto>>> GetMyCars()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdString, out int userId))
                return Unauthorized();

            var myCars = await _carService.GetCarsByUserIdAsync(userId);
            return Ok(myCars);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<CarDto>> CreateCar([FromBody] CarCreateDto dto)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdString, out int userId))
            {
                return Unauthorized("Не вдалося ідентифікувати користувача.");
            }

            var createdCar = await _carService.AddCarAsync(dto, userId);
            return Ok(createdCar);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult> UpdateCar(int id, [FromBody] CarUpdateDto dto)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role) ?? "User";

            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            await _carService.UpdateCarAsync(id, dto, userId, userRole);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> DeleteCar(int id)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role) ?? "User";

            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            await _carService.DeleteCarAsync(id, userId, userRole);
            return NoContent();
        }

        [HttpPost("{id}/images")]
        [Authorize]
        public async Task<ActionResult> UploadCarImages(int id, [FromForm] List<IFormFile> photos)
        {
            if (photos == null || photos.Count == 0)
                return BadRequest(new { message = "Не передано жодного фото." });

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            // ── ДОДАНО: Перевірка ліміту фотографій для Premium/Free ──
            var userProfile = await _userService.GetProfileAsync(userId);
            int maxPhotos = userProfile.IsPremium ? 20 : 5;

            if (photos.Count > maxPhotos)
            {
                return BadRequest(new { message = $"Для вашого акаунта максимально дозволено {maxPhotos} фото. Придбайте Premium для розширення ліміту." });
            }

            var uploadedImages = new List<ImageDto>();
            bool isMain = true;

            foreach (var photo in photos)
            {
                try
                {
                    var imageDto = await _imageService.UploadImageAsync(id, photo, isMain);
                    uploadedImages.Add(imageDto);
                    isMain = false;
                }
                catch (System.Exception ex)
                {
                    return BadRequest(new { message = $"Помилка завантаження фото: {ex.Message}" });
                }
            }

            return Ok(new { message = "Фото успішно завантажено", images = uploadedImages });
        }

        [HttpPost("{id}/favorite")]
        [Authorize]
        public async Task<ActionResult> ToggleFavorite(int id)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            await _userService.ToggleFavoriteAsync(userId, id);
            return Ok();
        }
    }
}