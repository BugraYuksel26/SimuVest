using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using SimuVest.Data;
using SimuVest.Models;
using SimuVest.Services;
using SimuVest.ViewModels;

namespace SimuVest.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly AppDbContext _context;
    private readonly IMarketDataService _marketDataService;

    public HomeController(ILogger<HomeController> logger, AppDbContext context, IMarketDataService marketDataService)
    {
        _logger = logger;
        _context = context;
        _marketDataService = marketDataService;
    }

    public async Task<IActionResult> Index()
    {
        var stocks = _context.Stocks
            .AsNoTracking()
            .Where(stock => stock.AktifMi)
            .ToList();

        var liveQuotes = await _marketDataService.GetQuotesAsync(
            stocks.Select(stock => stock.HisseKodu),
            HttpContext.RequestAborted);

        var snapshots = stocks
            .Select(stock => MapStockSnapshot(stock, liveQuotes))
            .ToList();

        var model = new HomePageViewModel
        {
            GeneratedAt = DateTime.Now,
            IsLiveData = liveQuotes.Count > 0,
            DataSourceLabel = liveQuotes.Count > 0 ? "Canli piyasa akisi" : "Yerel piyasa akisi",
            FeaturedStocks = snapshots
                .OrderByDescending(stock => stock.Volume)
                .Take(6)
                .ToList(),
            TopGainers = snapshots
                .OrderByDescending(stock => stock.WeeklyChange)
                .Take(3)
                .Select(stock => new HomeMiniStockViewModel(stock.Code, stock.Name, stock.Price, stock.WeeklyChange))
                .ToList(),
            TopLosers = snapshots
                .OrderBy(stock => stock.WeeklyChange)
                .Take(3)
                .Select(stock => new HomeMiniStockViewModel(stock.Code, stock.Name, stock.Price, stock.WeeklyChange))
                .ToList(),
            MarketHighlights =
            [
                new HomeHighlightViewModel("BIST 50 Taramasi", "50 Hisse", "Kod, isim, fiyat ve hacmi tek listede filtrele"),
                new HomeHighlightViewModel("Detay Analizi", "5 Grafik Araligi", "1G, 1H, 1A, 1Y ve 5Y akisini ayni hissede izle"),
                new HomeHighlightViewModel("Karar Simulasyonu", "Sanal Senaryo", "Gercek para kullanmadan hangi hissede nasil davranacagini test et"),
                new HomeHighlightViewModel("Piyasa Ozeti", "Kazanan / Kaybeden", "Yukselenleri, dusenleri ve hacimli hisseleri hizlica ayir")
            ]
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private static HomeStockCardViewModel MapStockSnapshot(Stock stock, IReadOnlyDictionary<string, LiveMarketQuote> liveQuotes)
    {
        var hasLiveQuote = liveQuotes.TryGetValue(stock.HisseKodu, out var liveQuote);

        return new HomeStockCardViewModel
        {
            Code = stock.HisseKodu,
            Name = stock.HisseAdi,
            Price = hasLiveQuote ? liveQuote!.Price : stock.GuncelFiyat,
            WeeklyChange = hasLiveQuote ? liveQuote!.WeeklyChange : stock.HaftalikDegisimOrani,
            Volume = hasLiveQuote && liveQuote!.Volume > 0 ? liveQuote.Volume : stock.IslemHacmi
        };
    }
}
