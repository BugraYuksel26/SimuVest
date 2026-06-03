using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimuVest.Data;
using SimuVest.Infrastructure;
using SimuVest.Services;
using SimuVest.ViewModels;

namespace SimuVest.Controllers;

public class DashboardController(AppDbContext context, IMarketDataService marketDataService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var user = await SessionUserContext.ResolveCurrentUserAsync(context, HttpContext, allowAutoSignIn: true, HttpContext.RequestAborted);

        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var holdings = await context.PortfolioItems
            .AsNoTracking()
            .Include(item => item.Stock)
            .Where(item => item.KullaniciId == user.KullaniciId)
            .ToListAsync();

        var watchlist = await context.WatchlistItems
            .AsNoTracking()
            .Include(item => item.Stock)
            .Where(item => item.KullaniciId == user.KullaniciId)
            .OrderByDescending(item => item.EklenmeTarihi)
            .ToListAsync();

        var recentTransactions = await context.Transactions
            .AsNoTracking()
            .Include(item => item.Stock)
            .Where(item => item.KullaniciId == user.KullaniciId)
            .OrderByDescending(item => item.IslemTarihi)
            .Take(8)
            .ToListAsync();

        var codes = holdings.Select(item => item.Stock?.HisseKodu)
            .Concat(watchlist.Select(item => item.Stock?.HisseKodu))
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        IReadOnlyDictionary<string, LiveMarketQuote> quotes = codes.Count > 0
            ? await marketDataService.GetQuotesAsync(codes!, HttpContext.RequestAborted)
            : new Dictionary<string, LiveMarketQuote>();

        var topHoldings = holdings
            .Where(item => item.Stock is not null)
            .Select(item =>
            {
                var stock = item.Stock!;
                var price = quotes.TryGetValue(stock.HisseKodu, out var quote) ? quote.Price : stock.GuncelFiyat;
                var marketValue = price * item.Adet;
                var costBasis = item.OrtalamaAlisFiyati * item.Adet;
                var profitLoss = marketValue - costBasis;
                var rate = costBasis > 0 ? (profitLoss / costBasis) * 100m : 0m;
                return new DashboardHoldingViewModel(stock.HisseKodu, stock.HisseAdi, item.Adet, price, marketValue, profitLoss, rate);
            })
            .OrderByDescending(item => item.MarketValue)
            .Take(5)
            .ToList();

        var watchlistPreview = watchlist
            .Where(item => item.Stock is not null)
            .Select(item =>
            {
                var stock = item.Stock!;
                var price = quotes.TryGetValue(stock.HisseKodu, out var quote) ? quote.Price : stock.GuncelFiyat;
                var changeRate = quotes.TryGetValue(stock.HisseKodu, out quote) ? quote.WeeklyChange : stock.HaftalikDegisimOrani;
                return new DashboardWatchlistViewModel(stock.HisseKodu, stock.HisseAdi, price, changeRate);
            })
            .Take(5)
            .ToList();

        var portfolioValue = topHoldings.Sum(item => item.MarketValue);
        var totalCost = holdings.Sum(item => item.OrtalamaAlisFiyati * item.Adet);

        var model = new DashboardViewModel
        {
            UserName = user.AdSoyad,
            CashBalance = user.SanalBakiye,
            PortfolioValue = holdings.Where(item => item.Stock is not null).Sum(item =>
            {
                var stock = item.Stock!;
                var price = quotes.TryGetValue(stock.HisseKodu, out var quote) ? quote.Price : stock.GuncelFiyat;
                return price * item.Adet;
            }),
            TotalEquity = user.SanalBakiye + holdings.Where(item => item.Stock is not null).Sum(item =>
            {
                var stock = item.Stock!;
                var price = quotes.TryGetValue(stock.HisseKodu, out var quote) ? quote.Price : stock.GuncelFiyat;
                return price * item.Adet;
            }),
            ProfitLoss = holdings.Where(item => item.Stock is not null).Sum(item =>
            {
                var stock = item.Stock!;
                var price = quotes.TryGetValue(stock.HisseKodu, out var quote) ? quote.Price : stock.GuncelFiyat;
                return (price - item.OrtalamaAlisFiyati) * item.Adet;
            }),
            PositionCount = holdings.Count,
            WatchlistCount = watchlist.Count,
            TopHoldings = topHoldings,
            WatchlistPreview = watchlistPreview,
            RecentTransactions = recentTransactions.Select(item => new DashboardTransactionViewModel(
                item.Stock?.HisseKodu ?? "-",
                item.Stock?.HisseAdi ?? "Silinmis hisse",
                item.IslemTuru,
                item.Adet,
                item.IslemFiyati,
                item.ToplamTutar,
                item.IslemTarihi)).ToList()
        };

        return View(model);
    }
}