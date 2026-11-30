using System.Diagnostics;
using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LunacyCars.DAL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LunacyCars.API.Controllers;

[ApiController, Authorize, Route("api/cars/{id:int}/market-analysis")]
public sealed class ListingAnalysisController(ApplicationDbContext db, IConfiguration config,
    ILogger<ListingAnalysisController> logger) : ControllerBase
{
    // Bound concurrent Python runtimes on the laptop. Cached requests never start a process.
    private static readonly SemaphoreSlim Slots = new(2);

    [HttpGet, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Get(int id, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();
        if (!await db.Users.AnyAsync(u => u.Id == userId && u.IsPremium && !u.IsBlocked, ct))
            return Forbid();
        var car = await db.Cars.AsNoTracking().Where(c => c.Id == id)
            .Select(c => new { c.Make, c.Model, c.Year, c.Mileage, c.FuelType, c.Transmission,
                c.Region, c.Price, c.Description }).SingleOrDefaultAsync(ct);
        if (car == null) return NotFound();

        var directory = config["MarketAnalysis:Directory"] ?? @"D:\LunacyCars_AI\ML";
        var day = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var listing = new { make = car.Make, model = car.Model, year = car.Year, km = car.Mileage,
            fuel = car.FuelType, gearbox = car.Transmission, region = car.Region, price_uah = car.Price,
            body = car.Model.Trim().Equals("EQS 580", StringComparison.OrdinalIgnoreCase)
                && car.Description?.Contains("кросовер", StringComparison.OrdinalIgnoreCase) == true ? "кросовер" : null };
        var payload = JsonSerializer.Serialize(new { listing, day });
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
        limit.CancelAfter(TimeSpan.FromSeconds(45));
        try
        {
            var manifest = await System.IO.File.ReadAllTextAsync(Path.Combine(directory, "stage_d", "release", "manifest.json"), limit.Token);
            var key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload + manifest)));
            Task<string?> Lookup() => db.Database.SqlQuery<string>(
                $"SELECT Result AS [Value] FROM dbo.ListingMarketScores WHERE CarId={id} AND InputHash={key}")
                .SingleOrDefaultAsync(limit.Token);
            var cached = await Lookup();
            if (cached != null) return Content(cached, "application/json");
            await Slots.WaitAsync(limit.Token);
            try
            {
                cached = await Lookup();
                if (cached != null) return Content(cached, "application/json");
                var result = await RunModel(directory, payload, limit.Token);
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    MERGE dbo.ListingMarketScores WITH (HOLDLOCK) AS t
                    USING (SELECT {id} AS CarId, {key} AS InputHash, {result} AS Result) AS s
                    ON t.CarId = s.CarId
                    WHEN MATCHED THEN UPDATE SET InputHash=s.InputHash, Result=s.Result
                    WHEN NOT MATCHED THEN INSERT(CarId,InputHash,Result) VALUES(s.CarId,s.InputHash,s.Result);
                    """, limit.Token);
                return Content(result, "application/json");
            }
            finally { Slots.Release(); }
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning(ex, "Market analysis unavailable for listing {Id}", id);
            return StatusCode(503, new { message = "Аналіз тимчасово недоступний. Спробуйте ще раз." });
        }
    }

    private async Task<string> RunModel(string directory, string payload, CancellationToken ct)
    {
        var start = new ProcessStartInfo(config["MarketAnalysis:Python"] ?? Path.Combine(directory, ".venv", "Scripts", "python.exe"))
        {
            WorkingDirectory = directory, UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = Encoding.UTF8
        };
        start.ArgumentList.Add(Path.Combine(directory, "score_for_site.py"));
        start.Environment["PYTHONIOENCODING"] = "utf-8";
        using var process = Process.Start(start) ?? throw new IOException("Python startup failed");
        try
        {
            var output = process.StandardOutput.ReadToEndAsync(ct);
            var errors = process.StandardError.ReadToEndAsync(ct);
            await process.StandardInput.WriteAsync(payload.AsMemory(), ct);
            process.StandardInput.Close();
            await process.WaitForExitAsync(ct);
            var diagnostic = await errors;
            if (process.ExitCode != 0) throw new IOException($"ML worker exited {process.ExitCode}: {diagnostic}");
            var result = (await output).Trim();
            using var json = JsonDocument.Parse(result);
            _ = json.RootElement.GetProperty("level").GetString();
            return result;
        }
        finally { if (!process.HasExited) process.Kill(entireProcessTree: true); }
    }
}
