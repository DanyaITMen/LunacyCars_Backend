using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using LunacyCars.Core.Entities;
using LunacyCars.DAL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LunacyCars.API.Controllers;

[ApiController, Route("api/community")]
public class CommunityController(ApplicationDbContext db) : ControllerBase
{
    private int Viewer => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
    public record NewPost([property:Required,StringLength(120)]string Title,
        [property:Required,StringLength(10000)]string Body,string Category);
    public record Reply([property:Required,StringLength(3000)]string Body,int? ParentId);
    public record Collection([property:Required,StringLength(120)]string Title, int[] CarIds, bool OnHome);

    [Authorize(Roles = "Admin"), HttpDelete("posts/{id:int}")]
    public async Task<IActionResult> DeletePost(int id)
    {
        var removed = await db.Posts.Where(p => p.Id == id).ExecuteDeleteAsync();
        return removed == 0 ? NotFound() : NoContent();
    }

    [Authorize(Roles = "Admin"), HttpDelete("collections/{id:int}")]
    public async Task<IActionResult> DeleteCollection(int id)
    {
        var removed = await db.Collections.Where(c => c.Id == id).ExecuteDeleteAsync();
        return removed == 0 ? NotFound() : NoContent();
    }

    [HttpGet("posts")]
    public async Task<IActionResult> Posts() => Ok(await db.Posts.OrderByDescending(p=>p.Id)
        .Select(p=>new {p.Id,p.Title,p.Category,p.CreatedAt,author=p.Author.Name,
            likes=p.Likes.Count,replies=p.Replies.Count}).ToListAsync());

    [Authorize,HttpPost("posts")]
    public async Task<IActionResult> CreatePost(NewPost input)
    {
        if(input.Category is not ("discussion" or "journal")) return BadRequest();
        var post=new ForumPost { Title=input.Title.Trim(), Body=input.Body.Trim(), Category=input.Category, AuthorId=Viewer };
        db.Posts.Add(post);
        await db.SaveChangesAsync();
        return Ok(new {post.Id});
    }

    [HttpGet("posts/{id:int}")]
    public async Task<IActionResult> Post(int id)
    {
        var canDelete = User.IsInRole("Admin");
        var post=await db.Posts.Where(p=>p.Id==id).Select(p=>new {p.Id,p.Title,p.Body,p.Category,p.CreatedAt,
            canDelete, author=p.Author.Name, likes=p.Likes.Count, liked=p.Likes.Any(l=>l.UserId==Viewer),
            replies=p.Replies.OrderBy(r=>r.Id).Select(r=>new {r.Id,r.ParentId,r.Body,r.CreatedAt,author=r.Author.Name}).ToList()
        }).SingleOrDefaultAsync();
        return post==null ? NotFound() : Ok(post);
    }

    [Authorize,HttpPut("posts/{id:int}/like")]
    public async Task<IActionResult> Like(int id)
    {
        if(!await db.Posts.AnyAsync(p=>p.Id==id)) return NotFound();
        db.Set<PostLike>().Add(new PostLike{ForumPostId=id,UserId=Viewer});
        try {await db.SaveChangesAsync();}
        catch(DbUpdateException e) when(e.InnerException is Microsoft.Data.SqlClient.SqlException { Number:2601 or 2627 }) {}
        return NoContent();
    }

    [Authorize,HttpDelete("posts/{id:int}/like")]
    public async Task<IActionResult> Unlike(int id)
    {
        await db.Set<PostLike>().Where(l=>l.ForumPostId==id && l.UserId==Viewer).ExecuteDeleteAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin"), HttpDelete("posts/{id:int}/replies/{replyId:int}")]
    public async Task<IActionResult> DeleteReply(int id, int replyId)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var replies = db.Set<PostReply>().Where(r => r.ForumPostId == id);
        var target = replies.Where(r => r.Id == replyId);
        var reply = await target.Select(r => new { r.ParentId }).SingleOrDefaultAsync();
        if (reply == null) return NotFound();

        await replies.Where(r => r.ParentId == replyId)
            .ExecuteUpdateAsync(update => update.SetProperty(r => r.ParentId, reply.ParentId));
        await target.ExecuteDeleteAsync();
        await transaction.CommitAsync();
        return NoContent();
    }

    [Authorize,HttpPost("posts/{id:int}/replies")]
    public async Task<IActionResult> Respond(int id, Reply input)
    {
        if(!await db.Posts.AnyAsync(p=>p.Id==id)) return NotFound();
        if(input.ParentId.HasValue && !await db.Set<PostReply>().AnyAsync(r=>r.Id==input.ParentId && r.ForumPostId==id))
            return BadRequest();
        var reply=new PostReply {ForumPostId=id,AuthorId=Viewer,ParentId=input.ParentId,Body=input.Body.Trim()};
        db.Add(reply);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException e) when (e.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 547 })
        {
            return Conflict(new { message = "Допис або коментар уже видалено. Оновіть сторінку." });
        }
        return Ok(new {reply.Id});
    }

    [HttpGet("collections")]
    public async Task<IActionResult> Collections(bool home=false) => Ok(await db.Collections
        .Where(c=>!home || c.OnHome).OrderByDescending(c=>c.Id)
        .Select(c=>new {c.Id,c.Title,author=c.Author.Name,count=c.Items.Count,c.OnHome}).ToListAsync());

    [Authorize,HttpPost("collections")]
    public async Task<IActionResult> CreateCollection(Collection input)
    {
        var ids=input.CarIds.Distinct().ToArray();
        if(ids.Length is <3 or >5 || ids.Length!=input.CarIds.Length) return BadRequest();
        if(await db.Cars.CountAsync(c=>ids.Contains(c.Id) && !c.IsSold)!=ids.Length)
            return BadRequest(new {message="Одне з оголошень уже недоступне. Оновіть список."});
        var collection=new CarCollection {Title=input.Title.Trim(), AuthorId=Viewer,OnHome=input.OnHome,
            Items=ids.Select((id,i)=>new CollectionCar{CarId=id,Position=i}).ToList()};
        db.Collections.Add(collection);
        await db.SaveChangesAsync();
        return Ok(new {collection.Id});
    }

    [HttpGet("collections/{id:int}")]
    public async Task<IActionResult> CollectionDetail(int id)
    {
        var canDelete = User.IsInRole("Admin");
        var item=await db.Collections.Where(c=>c.Id==id).Select(c=>new {c.Id,c.Title,c.OnHome,canDelete,author=c.Author.Name,
            cars=c.Items.OrderBy(i=>i.Position).Select(i=>new {i.Car.Id,i.Car.Make,i.Car.Model,i.Car.Year,i.Car.Price,i.Car.IsSold,
                image=i.Car.Images.OrderByDescending(x=>x.IsMain).ThenBy(x=>x.Id).Select(x=>x.Url).FirstOrDefault()}).ToList()
        }).SingleOrDefaultAsync();
        return item==null ? NotFound() : Ok(item);
    }
}
