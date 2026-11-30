using System.Security.Claims;
using LunacyCars.Core.Entities;
using LunacyCars.Core.Enums;
using LunacyCars.DAL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LunacyCars.API.Controllers;

[Authorize, ApiController, Route("api/reports")]
public class ReportsController(ApplicationDbContext db) : ControllerBase
{
    public record Complaint(string Kind, int TargetId, string Reason);
    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> Submit(Complaint input)
    {
        if (input.Reason is not ("fraud" or "spam" or "misleading")) return BadRequest();
        var report = new ContentReport { ReporterId = Me, Kind = input.Kind, TargetId = input.TargetId, Reason = input.Reason };
        switch (input.Kind)
        {
            case "seller":
                var seller = await db.Users.FindAsync(input.TargetId);
                if (seller == null) return NotFound();
                report.OwnerId = seller.Id; report.Subject = seller.Name; report.Path = $"/sellers/{seller.Id}";
                break;
            case "car":
                var car = await db.Cars.FindAsync(input.TargetId);
                if (car == null) return NotFound();
                report.OwnerId = car.UserId; report.Subject = $"{car.Make} {car.Model} ({car.Year})"; report.Path = $"/cars/{car.Id}";
                break;
            case "comment":
                var comment = await db.SellerComments.Include(c => c.Author).FirstOrDefaultAsync(c => c.Id == input.TargetId);
                if (comment == null) return NotFound();
                report.OwnerId = comment.AuthorId; report.Subject = $"{comment.Author.Name} · {comment.Text}";
                report.Path = $"/sellers/{comment.SellerId}#comment-{comment.Id}";
                break;
            default: return BadRequest();
        }
        db.Reports.Add(report);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        { return Conflict(new { message = "Ваша скарга вже на розгляді." }); }
        return NoContent();
    }

    [Authorize(Roles = "Admin"), HttpGet]
    public async Task<IActionResult> Queue() => Ok(await db.Reports.Where(r => r.Resolution == null)
        .OrderBy(r => r.Id).Select(r => new { r.Id, r.Kind, r.Reason, r.Subject, r.Path,
            owner = db.Users.Where(u => u.Id == r.OwnerId).Select(u => u.Name).FirstOrDefault(),
            canBlock = db.Users.Any(u => u.Id == r.OwnerId && !u.IsBlocked && u.Role != UserRole.Admin) }).ToListAsync());

    [Authorize(Roles = "Admin"), HttpPost("{id:int}/{actionName}")]
    public async Task<IActionResult> Resolve(int id, string actionName)
    {
        if (actionName is not ("dismiss" or "block" or "delete")) return BadRequest();
        await using var tx = await db.Database.BeginTransactionAsync();
        var report = await db.Reports.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
        if (report == null) return NotFound();
        if (actionName == "delete" && report.Kind == "seller") return BadRequest();
        var claimed = await db.Reports.Where(r => r.Id == id && r.Resolution == null)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.Resolution,actionName).SetProperty(r => r.UpdatedAt,DateTime.UtcNow));
        if (claimed == 0) return Conflict();
        if (actionName == "block")
        {
            if (await db.Users.Where(u => u.Id == report.OwnerId && u.Role != UserRole.Admin)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsBlocked,true)) == 0) return BadRequest();
        }
        if (actionName == "delete" && report.Kind == "car")
            await db.Cars.Where(c => c.Id == report.TargetId).ExecuteDeleteAsync();
        if (actionName == "delete" && report.Kind == "comment")
            await db.SellerComments.Where(c => c.Id == report.TargetId).ExecuteDeleteAsync();
        await tx.CommitAsync();
        return NoContent();
    }
}
