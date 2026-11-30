using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LunacyCars.Core.Entities;
using LunacyCars.DAL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LunacyCars.API.Controllers;

[Authorize, ApiController, Route("api/activity")]
public class ActivityController(ApplicationDbContext db) : ControllerBase
{
    private int Me => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("notices")]
    public async Task<IActionResult> Notices(int? before)
    {
        var mine = db.Notices.Where(n => n.UserId == Me);
        var rows = await mine.Where(n => !before.HasValue || n.Id < before.Value)
            .OrderByDescending(n => n.Id).Take(31)
            .Select(n => new { n.Id, n.Kind, n.Text, n.TargetId, n.CarId, n.IsRead, n.CreatedAt }).ToListAsync();
        return Ok(new { items = rows.Take(30), more = rows.Count > 30, unread = await mine.CountAsync(n => !n.IsRead) });
    }

    [HttpPost("notices/{id:int}/read")]
    public async Task<IActionResult> Read(int id)
    {
        await db.Notices.Where(n => n.UserId == Me && n.Id == id).ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead,true));
        return NoContent();
    }

    [HttpGet("follows/{id:int}")]
    public async Task<IActionResult> Following(int id) =>
        Ok(new { following = await db.Follows.AnyAsync(f => f.UserId == Me && f.SellerId == id), own = id == Me });

    [HttpPut("follows/{id:int}")]
    public async Task<IActionResult> Follow(int id)
    {
        if (id == Me || !await db.Users.AnyAsync(u => u.Id == id && !u.IsBlocked)) return BadRequest();
        if (!await db.Follows.AnyAsync(f => f.UserId == Me && f.SellerId == id))
        {
            db.Follows.Add(new SellerFollow { UserId = Me, SellerId = id });
            try { await db.SaveChangesAsync(); }
            catch (DbUpdateException ex) when (IsDuplicate(ex)) { }
        }
        return NoContent();
    }

    [HttpDelete("follows/{id:int}")]
    public async Task<IActionResult> Unfollow(int id)
    {
        await db.Follows.Where(f => f.UserId == Me && f.SellerId == id).ExecuteDeleteAsync();
        return NoContent();
    }

    [HttpGet("searches")]
    public async Task<IActionResult> Searches()
    {
        var rows = await db.Searches.Where(s => s.UserId == Me).OrderByDescending(s => s.Id).ToListAsync();
        return Ok(rows.Select(s => new { s.Id, criteria = JsonSerializer.Deserialize<SearchCriteria>(s.CriteriaJson) }));
    }

    [HttpPost("searches")]
    public async Task<IActionResult> SaveSearch(SearchCriteria criteria)
    {
        if (criteria.PriceMin < 0 || criteria.PriceMax < 0 || criteria.PriceMin > criteria.PriceMax ||
            criteria.YearMin > criteria.YearMax) return BadRequest();
        var json = JsonSerializer.Serialize(criteria);
        if (json.Length > 3000) return BadRequest();
        var key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json)));
        var existing = await db.Searches.FirstOrDefaultAsync(s => s.UserId == Me && s.FilterKey == key);
        if (existing != null) return Ok(new { existing.Id, criteria });
        var search = new SavedSearch { UserId = Me, CriteriaJson = json, FilterKey = key };
        db.Searches.Add(search);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (IsDuplicate(ex))
        {
            var id = await db.Searches.Where(s => s.UserId == Me && s.FilterKey == key).Select(s => s.Id).SingleAsync();
            return Ok(new { id, criteria });
        }
        return Ok(new { search.Id, criteria });
    }

    private static bool IsDuplicate(DbUpdateException ex) =>
        ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 };

    [HttpDelete("searches/{id:int}")]
    public async Task<IActionResult> RemoveSearch(int id)
    {
        await db.Searches.Where(s => s.UserId == Me && s.Id == id).ExecuteDeleteAsync();
        return NoContent();
    }
}
