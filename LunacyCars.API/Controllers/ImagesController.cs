using Microsoft.AspNetCore.Mvc;

namespace LunacyCars.API.Controllers;

public partial class ListingEditorController
{
    [HttpPost("/api/images/{id:int}")]
    public Task<IActionResult> UploadImage(int id, IFormFile file, [FromQuery] bool isMain = false)
        => Save(id, new PhotosForm { Photos = new() { file } }, null, single: true, makeMain: isMain);
}
