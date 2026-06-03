using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimuVest.Data;
using SimuVest.Services;
using SimuVest.ViewModels;

namespace SimuVest.Controllers;

public class MarketSummaryController(AppDbContext context, IMarketDataService marketDataService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var stocks = await context.Stocks
            .AsNoTracking()
            .Where(item => item.AktifMi)
            .OrderBy(item => item.HisseKodu)
            .ToListAsync();

        var quotes = await marketDataService.GetQuotesAsync(stocks.Select(item => item.HisseKodu), HttpContext.RequestAborted);

        var items = stocks.Select(stock =>
        {
            var hasLiveQuote = quotes.TryGetValue(stock.HisseKodu, out var quote);
            return new MarketSummaryRowViewModel(
                stock.HisseKodu,
                stock.HisseAdi,
                hasLiveQuote ? quote!.Price : stock.GuncelFiyat,
                hasLiveQuote ? quote!.WeeklyChange : stock.HaftalikDegisimOrani,
                hasLiveQuote && quote!.Volume > 0 ? quote.Volume : stock.IslemHacmi);
        }).ToList();

        var averageChange = items.Count > 0 ? items.Average(item => item.ChangeRate) : 0m;
        var totalVolume = items.Sum(item => item.Volume);
        var positiveCount = items.Count(item => item.ChangeRate >= 0);

        var model = new MarketSummaryPageViewModel
        {
            GeneratedAt = DateTime.Now,
            IsLiveData = quotes.Count > 0,
            DataSourceLabel = quotes.Count > 0 ? "Canli piyasa akisi" : "Yerel veri akisi",
            Headlines =
            [
                new MarketHeadlineViewModel("Pozitif kapanis", $"{positiveCount}/{items.Count}", "Haftalik degisimde artida duran hisseler"),
                new MarketHeadlineViewModel("Ortalama degisim", $"{averageChange:+0.00;-0.00;0.00}%", "BIST 50 geneli haftalik ortalama"),
                new MarketHeadlineViewModel("Toplam hacim", $"{(totalVolume / 1000000000m):N2} Mr", "Liste genelindeki toplam islem hacmi")
            ],
            TopGainers = items.OrderByDescending(item => item.ChangeRate).Take(10).ToList(),
            TopLosers = items.OrderBy(item => item.ChangeRate).Take(10).ToList(),
            HighestVolume = items.OrderByDescending(item => item.Volume).Take(10).ToList()
        };

        return View(model);
    }
}