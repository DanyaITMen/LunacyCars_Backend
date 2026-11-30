using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using LunacyCars.Core.Entities;
using LunacyCars.DAL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LunacyCars.API.Controllers;

[ApiController]
[Route("api/sellers/{sellerId:int}")]
public class SellersController(ApplicationDbContext db) : ControllerBase
{
    public record CommentInput([property: Required, StringLength(2000)] string Text);

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Profile(int sellerId, CancellationToken ct)
    {
        var seller = await db.Users.Where(u => u.Id == sellerId)
            .Select(u => new { u.Id, u.Name, u.IsDealership, u.IsPremium, u.CreatedAt }).SingleOrDefaultAsync(ct);
        if (seller == null) return NotFound();

        var cars = await db.Cars.Where(c => c.UserId == sellerId).OrderByDescending(c => c.Id)
            .Select(c => new { c.Id, c.Make, c.Model, c.Year, c.IsSold, c.Price, c.Mileage, c.Region,
                imageUrl = c.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.Id).Select(i => i.Url).FirstOrDefault() }).ToListAsync(ct);
        var comments = await db.SellerComments.Where(c => c.SellerId == sellerId)
            .OrderByDescending(c => c.Id)
            .Select(c => new { c.Id, authorName = c.Author.Name, c.Text, c.CreatedAt }).ToListAsync(ct);
        return Ok(new { seller, cars, comments, canModerate = User.IsInRole("Admin") });
    }

    [Authorize]
    [HttpPost("comments")]
    public async Task<IActionResult> Add(int sellerId, CommentInput input, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var authorId)) return Unauthorized();
        if (!await db.Users.AnyAsync(u => u.Id == sellerId, ct)) return NotFound();
        var name = await db.Users.Where(u => u.Id == authorId).Select(u => u.Name).SingleOrDefaultAsync(ct);
        if (name == null) return Unauthorized();

        var comment = new SellerComment { SellerId = sellerId, AuthorId = authorId, Text = input.Text.Trim() };
        if (authorId != sellerId) db.Notices.Add(new MarketNotice { Kind = "comment", UserId = sellerId,
            TargetId = sellerId, Text = $"{name} залишає коментар у вашому профілі" });
        db.SellerComments.Add(comment);
        await db.SaveChangesAsync(ct);
        return Ok(new { comment.Id, authorName = name, comment.Text, comment.CreatedAt });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("comments/{commentId:int}")]
    public async Task<IActionResult> Remove(int sellerId, int commentId, CancellationToken ct)
    {
        var removed = await db.SellerComments.Where(c => c.Id == commentId && c.SellerId == sellerId)
            .ExecuteDeleteAsync(ct);
        return removed == 0 ? NotFound() : NoContent();
    }
}
