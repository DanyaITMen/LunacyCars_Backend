using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using LunacyCars.Core.Entities;
using LunacyCars.DAL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LunacyCars.API.Controllers;

[Authorize]
[ApiController]
[Route("api/support")]
public class SupportController(ApplicationDbContext db) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public record PostMessage([property: Required, StringLength(2000)] string Text);

    [HttpGet("incoming")]
    public async Task<IActionResult> Incoming()
    {
        var userId = UserId;
        var messages = User.IsInRole("Admin")
            ? db.SupportMessages.Where(m => m.SenderId == m.CustomerId && m.SenderId != userId)
            : db.SupportMessages.Where(m => m.CustomerId == userId && m.SenderId != userId);
        return Ok(await messages.GroupBy(m => m.CustomerId)
            .Select(g => new { customerId = g.Key, lastId = g.Max(m => m.Id) }).ToListAsync());
    }

    [HttpGet("me")]
    public Task<IActionResult> MyHistory() => History(UserId);

    [HttpPost("me")]
    public Task<IActionResult> Contact(PostMessage input) => Save(UserId, input);

    [Authorize(Roles = "Admin")]
    [HttpGet("inbox")]
    public async Task<IActionResult> Inbox() => Ok(await db.SupportMessages
        .GroupBy(m => new { m.CustomerId, m.Customer.Name })
        .Select(g => new { id = g.Key.CustomerId, title = g.Key.Name,
            preview = g.OrderByDescending(m => m.Id).Select(m => m.Text).First(), lastId = g.Max(m => m.Id) })
        .OrderByDescending(r => r.lastId).ToListAsync());

    [Authorize(Roles = "Admin")]
    [HttpGet("inbox/{id:int}")]
    public Task<IActionResult> CustomerHistory(int id) => History(id);

    [Authorize(Roles = "Admin")]
    [HttpPost("inbox/{id:int}")]
    public async Task<IActionResult> Reply(int id, PostMessage input)
    {
        if (!await db.SupportMessages.AnyAsync(m => m.CustomerId == id)) return NotFound();
        return await Save(id, input);
    }

    private async Task<IActionResult> History(int id) => Ok(await db.SupportMessages
        .Where(m => m.CustomerId == id).OrderBy(m => m.Id)
        .Select(m => new { m.Id, m.Text, m.SenderId, senderName = m.CustomerId == m.SenderId ? m.Customer.Name : "Підтримка Lunacy Cars", m.CreatedAt })
        .ToListAsync());

    private async Task<IActionResult> Save(int id, PostMessage input)
    {
        if (id != UserId) db.Notices.Add(new MarketNotice { Kind = "support", UserId = id, Text = "Служба підтримки відповіла на ваше звернення" });
        db.SupportMessages.Add(new SupportMessage { CustomerId = id, SenderId = UserId, Text = input.Text.Trim() });
        await db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("chats")]
    public async Task<IActionResult> Chats() => Ok(await db.ChatRooms
        .OrderByDescending(r => r.Messages.Max(m => (DateTime?)m.CreatedAt))
        .Select(r => new { r.Id, title = r.Buyer.Name + " · " + r.Seller.Name,
            preview = r.Car.Make + " " + r.Car.Model + " (" + r.Car.Year + ")" }).ToListAsync());

    [Authorize(Roles = "Admin")]
    [HttpGet("chats/{id:int}")]
    public async Task<IActionResult> ChatHistory(int id) => Ok(await db.Messages
        .Where(m => m.ChatRoomId == id).OrderBy(m => m.CreatedAt).ThenBy(m => m.Id)
        .Select(m => new { m.Id, m.Text, m.SenderId, senderName = m.Sender.Name, m.CreatedAt }).ToListAsync());
}
