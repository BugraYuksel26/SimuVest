using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimuVest.Data;
using SimuVest.Infrastructure;
using SimuVest.Models;
using SimuVest.Services;
using SimuVest.ViewModels;

namespace SimuVest.Controllers;

public class WatchlistController(AppDbContext context, IMarketDataService marketDataService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var user = await SessionUserContext.ResolveCurrentUserAsync(context, HttpContext, allowAutoSignIn: true, HttpContext.RequestAborted);

        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var items = await context.WatchlistItems
            .AsNoTracking()
            .Include(item => item.Stock)
            .Where(item => item.KullaniciId == user.KullaniciId)
            .OrderByDescending(item => item.EklenmeTarihi)
            .ToListAsync();

        var codes = items.Select(item => item.Stock?.HisseKodu)
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        IReadOnlyDictionary<string, LiveMarketQuote> quotes = codes.Count > 0
            ? await marketDataService.GetQuotesAsync(codes!, HttpContext.RequestAborted)
            : new Dictionary<string, LiveMarketQuote>();

        var model = new WatchlistPageViewModel
        {
            UserName = user.AdSoyad,
            Count = items.Count,
            Items = items
                .Where(item => item.Stock is not null)
                .Select(item =>
                {
                    var stock = item.Stock!;
                    var price = quotes.TryGetValue(stock.HisseKodu, out var quote) ? quote.Price : stock.GuncelFiyat;
                    var changeRate = quotes.TryGetValue(stock.HisseKodu, out quote) ? quote.WeeklyChange : stock.HaftalikDegisimOrani;
                    var volume = quotes.TryGetValue(stock.HisseKodu, out quote) && quote.Volume > 0 ? quote.Volume : stock.IslemHacmi;

                    return new WatchlistRowViewModel
                    {
                        Code = stock.HisseKodu,
                        Name = stock.HisseAdi,
                        Description = stock.Aciklama ?? string.Empty,
                        Price = price,
                        ChangeRate = changeRate,
                        Volume = volume,
                        AddedAt = item.EklenmeTarihi
                    };
                })
                .ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(string code, string? returnUrl)
    {
        var user = await SessionUserContext.ResolveCurrentUserAsync(context, HttpContext, allowAutoSignIn: true, HttpContext.RequestAborted);

        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var normalizedCode = code.Trim().ToUpperInvariant();
        var stock = await context.Stocks.FirstOrDefaultAsync(item => item.AktifMi && item.HisseKodu == normalizedCode);

        if (stock is null)
        {
            TempData["StatusMessage"] = "Izleme listesi islemi icin hisse bulunamadi.";
            TempData["StatusTone"] = "danger";
            return RedirectToAction("Index", "Stocks");
        }

        var watchItem = await context.WatchlistItems.FirstOrDefaultAsync(item => item.KullaniciId == user.KullaniciId && item.HisseId == stock.HisseId);

        if (watchItem is null)
        {
            context.WatchlistItems.Add(new WatchlistItem
            {
                KullaniciId = user.KullaniciId,
                HisseId = stock.HisseId,
                EklenmeTarihi = DateTime.UtcNow
            });

            TempData["StatusMessage"] = $"{normalizedCode} izleme listesine eklendi.";
            TempData["StatusTone"] = "success";
        }
        else
        {
            context.WatchlistItems.Remove(watchItem);
            TempData["StatusMessage"] = $"{normalizedCode} izleme listesinden cikarildi.";
            TempData["StatusTone"] = "success";
        }

        await context.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }
}