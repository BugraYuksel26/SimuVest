using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimuVest.Data;
using SimuVest.Infrastructure;
using SimuVest.Models;
using SimuVest.Services;
using SimuVest.ViewModels;

namespace SimuVest.Controllers;

public class PortfolioController(AppDbContext context, IMarketDataService marketDataService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var user = await SessionUserContext.ResolveCurrentUserAsync(context, HttpContext, allowAutoSignIn: true, HttpContext.RequestAborted);

        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var items = await context.PortfolioItems
            .AsNoTracking()
            .Include(item => item.Stock)
            .Where(item => item.KullaniciId == user.KullaniciId)
            .OrderByDescending(item => item.SonGuncellemeTarihi)
            .ToListAsync();

        var codes = items.Select(item => item.Stock?.HisseKodu)
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        IReadOnlyDictionary<string, LiveMarketQuote> quotes = codes.Count > 0
            ? await marketDataService.GetQuotesAsync(codes!, HttpContext.RequestAborted)
            : new Dictionary<string, LiveMarketQuote>();

        var holdings = items
            .Where(item => item.Stock is not null)
            .Select(item =>
            {
                var stock = item.Stock!;
                var lastPrice = quotes.TryGetValue(stock.HisseKodu, out var quote) ? quote.Price : stock.GuncelFiyat;
                var costBasis = item.OrtalamaAlisFiyati * item.Adet;
                var marketValue = lastPrice * item.Adet;
                var profitLoss = marketValue - costBasis;
                var profitLossRate = costBasis > 0 ? (profitLoss / costBasis) * 100m : 0m;

                return new PortfolioHoldingViewModel
                {
                    Code = stock.HisseKodu,
                    Name = stock.HisseAdi,
                    Quantity = item.Adet,
                    AveragePrice = item.OrtalamaAlisFiyati,
                    LastPrice = lastPrice,
                    CostBasis = costBasis,
                    MarketValue = marketValue,
                    ProfitLoss = profitLoss,
                    ProfitLossRate = profitLossRate
                };
            })
            .OrderByDescending(item => item.MarketValue)
            .ToList();

        var portfolioValue = holdings.Sum(item => item.MarketValue);

        var model = new PortfolioPageViewModel
        {
            UserName = user.AdSoyad,
            CashBalance = user.SanalBakiye,
            PortfolioValue = portfolioValue,
            TotalEquity = user.SanalBakiye + portfolioValue,
            ProfitLoss = holdings.Sum(item => item.ProfitLoss),
            Holdings = holdings
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Buy(string code, int quantity, string? returnUrl)
    {
        return await ExecuteTradeAsync(code, quantity, "Alis", returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sell(string code, int quantity, string? returnUrl)
    {
        return await ExecuteTradeAsync(code, quantity, "Satis", returnUrl);
    }

    private async Task<IActionResult> ExecuteTradeAsync(string? code, int quantity, string type, string? returnUrl)
    {
        var user = await SessionUserContext.ResolveCurrentUserAsync(context, HttpContext, allowAutoSignIn: true, HttpContext.RequestAborted);

        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (string.IsNullOrWhiteSpace(code) || quantity <= 0)
        {
            TempData["StatusMessage"] = "Gecerli bir hisse ve lot miktari gir.";
            TempData["StatusTone"] = "danger";
            return RedirectToSafeReturnUrl(returnUrl, code);
        }

        var normalizedCode = code.Trim().ToUpperInvariant();
        var stock = await context.Stocks.FirstOrDefaultAsync(item => item.AktifMi && item.HisseKodu == normalizedCode);

        if (stock is null)
        {
            TempData["StatusMessage"] = "Hisse bulunamadi.";
            TempData["StatusTone"] = "danger";
            return RedirectToAction("Index", "Stocks");
        }

        var price = await ResolveCurrentPriceAsync(stock);
        var total = price * quantity;
        var portfolioItem = await context.PortfolioItems.FirstOrDefaultAsync(item => item.KullaniciId == user.KullaniciId && item.HisseId == stock.HisseId);

        if (type == "Alis")
        {
            if (user.SanalBakiye < total)
            {
                TempData["StatusMessage"] = "Bakiye bu alim icin yetersiz.";
                TempData["StatusTone"] = "danger";
                return RedirectToSafeReturnUrl(returnUrl, normalizedCode);
            }

            if (portfolioItem is null)
            {
                portfolioItem = new PortfolioItem
                {
                    KullaniciId = user.KullaniciId,
                    HisseId = stock.HisseId,
                    Adet = quantity,
                    OrtalamaAlisFiyati = price,
                    SonGuncellemeTarihi = DateTime.UtcNow
                };
                context.PortfolioItems.Add(portfolioItem);
            }
            else
            {
                var newQuantity = portfolioItem.Adet + quantity;
                var newCost = (portfolioItem.OrtalamaAlisFiyati * portfolioItem.Adet) + total;
                portfolioItem.Adet = newQuantity;
                portfolioItem.OrtalamaAlisFiyati = newQuantity > 0 ? newCost / newQuantity : price;
                portfolioItem.SonGuncellemeTarihi = DateTime.UtcNow;
            }

            user.SanalBakiye -= total;
        }
        else
        {
            if (portfolioItem is null || portfolioItem.Adet < quantity)
            {
                TempData["StatusMessage"] = "Satilacak kadar lot bulunmuyor.";
                TempData["StatusTone"] = "danger";
                return RedirectToSafeReturnUrl(returnUrl, normalizedCode);
            }

            portfolioItem.Adet -= quantity;
            portfolioItem.SonGuncellemeTarihi = DateTime.UtcNow;
            user.SanalBakiye += total;

            if (portfolioItem.Adet == 0)
            {
                context.PortfolioItems.Remove(portfolioItem);
            }
        }

        context.Transactions.Add(new Transaction
        {
            KullaniciId = user.KullaniciId,
            HisseId = stock.HisseId,
            IslemTuru = type,
            Adet = quantity,
            IslemFiyati = price,
            ToplamTutar = total,
            IslemTarihi = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        TempData["StatusMessage"] = type == "Alis"
            ? $"{normalizedCode} icin {quantity} lot alim kaydedildi."
            : $"{normalizedCode} icin {quantity} lot satis kaydedildi.";
        TempData["StatusTone"] = "success";

        return RedirectToSafeReturnUrl(returnUrl, normalizedCode);
    }

    private async Task<decimal> ResolveCurrentPriceAsync(Stock stock)
    {
        var quote = await marketDataService.GetQuotesAsync([stock.HisseKodu], HttpContext.RequestAborted);
        return quote.TryGetValue(stock.HisseKodu, out var liveQuote) ? liveQuote.Price : stock.GuncelFiyat;
    }

    private IActionResult RedirectToSafeReturnUrl(string? returnUrl, string? code)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        if (!string.IsNullOrWhiteSpace(code))
        {
            return RedirectToAction("Details", "Stocks", new { id = code });
        }

        return RedirectToAction(nameof(Index));
    }
}