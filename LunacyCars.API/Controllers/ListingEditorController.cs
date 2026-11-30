using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Claims;
using LunacyCars.BLL.Interfaces;
using LunacyCars.Core.Entities;
using LunacyCars.DAL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LunacyCars.API.Controllers;

[Authorize]
[ApiController]
[Route("api/cars/{id:int}")]
public partial class ListingEditorController(ApplicationDbContext db, IImageService storage) : ControllerBase
{
    public class PhotosForm
    {
        public List<IFormFile> Photos { get; set; } = new();
        public List<int> EvidenceIndexes { get; set; } = new();
    }

    public class EditForm : PhotosForm
    {
        [Required]
        public string? Price { get; set; }
        public string? Description { get; set; }
        public DateOnly? LastServiceDate { get; set; }
        [StringLength(2000)] public string? ReportedDamage { get; set; }
        public List<int> RemoveIds { get; set; } = new();
        public List<int> EvidenceIds { get; set; } = new();
        public bool MarkSold { get; set; }
    }

    [HttpPost("images")]
    public Task<IActionResult> Upload(int id, [FromForm] PhotosForm form) => Save(id, form, null);

    [HttpPost("edit")]
    public Task<IActionResult> Edit(int id, [FromForm] EditForm form) => Save(id, form, form);

    private async Task<IActionResult> Save(int id, PhotosForm form, EditForm? edit, bool single = false, bool makeMain = false)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var car = await db.Cars.Include(c => c.Images).Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
        if (car == null) return NotFound();
        if (car.UserId != userId && !User.IsInRole("Admin")) return Forbid();
        if (edit == null && form.Photos.Count == 0) return BadRequest(new { message = "Оберіть фото." });
        if (form.EvidenceIndexes.Any(i => i < 0 || i >= form.Photos.Count)) return BadRequest();
        var removed = car.Images.Where(i => edit?.RemoveIds.Contains(i.Id) == true).ToList();
        var kept = car.Images.Except(removed).OrderByDescending(i => i.IsMain).ThenBy(i => i.Id).ToList();
        var limit = car.User.IsPremium ? 20 : 5;
        if (form.Photos.Count > 0 && kept.Count + form.Photos.Count > limit)
            return BadRequest(new { message = $"Для цього оголошення дозволено до {limit} фотографій." });

        if (edit != null)
        {
            if (edit.LastServiceDate > DateOnly.FromDateTime(DateTime.Today))
                return BadRequest(new { message = "Дата останнього ТО не може бути в майбутньому." });
            if (!decimal.TryParse(edit.Price, System.Globalization.NumberStyles.AllowDecimalPoint,
                    System.Globalization.CultureInfo.InvariantCulture, out var price) ||
                price <= 0 || price > 9999999999999999.99m || decimal.Round(price, 2) != price)
                return BadRequest(new { message = "Вкажіть додатну ціну з точністю до копійок." });
            car.Price = price;
            car.Description = edit.Description?.Trim();
            car.ReportedDamage = edit.ReportedDamage?.Trim();
            car.LastServiceDate = edit.LastServiceDate;
            car.IsSold |= edit.MarkSold;
            car.UpdatedAt = DateTime.UtcNow;
            db.RemoveRange(removed);
            foreach (var image in kept) image.IsEvidence = edit.EvidenceIds.Contains(image.Id);
        }

        var added = new List<Image>();
        try
        {
            for (int i = 0; i < form.Photos.Count; i++)
            {
                var url = await storage.StoreAsync(form.Photos[i]);
                var photo = new Image { CarId = id, Url = url, IsEvidence = form.EvidenceIndexes.Contains(i) };
                added.Add(photo);
                db.Add(photo);
            }
            var gallery = kept.Concat(added).ToList();
            foreach (var photo in gallery) photo.IsMain = photo == (makeMain ? added[0] : gallery[0]);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (ArgumentException ex)
        {
            foreach (var photo in added) storage.RemoveFile(photo.Url);
            return BadRequest(new { message = ex.Message });
        }
        catch
        {
            foreach (var photo in added) storage.RemoveFile(photo.Url);
            throw;
        }
        foreach (var photo in removed) storage.RemoveFile(photo.Url);
        if (single) return Ok(new { added[0].Id, added[0].Url, added[0].IsMain, added[0].IsEvidence });
        return Ok(new { images = added.Select(p => new { p.Id, p.Url, p.IsMain, p.IsEvidence }) });
    }
}
