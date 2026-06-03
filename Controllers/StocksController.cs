using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimuVest.Data;
using SimuVest.Infrastructure;
using SimuVest.Models;
using SimuVest.Services;
using SimuVest.ViewModels;

namespace SimuVest.Controllers;

public class StocksController(AppDbContext context, IMarketDataService marketDataService) : Controller
{
    private static readonly (string Key, string Label, MarketChartRange Range)[] ChartRanges =
    [
        ("1G", "1 gun", MarketChartRange.OneDay),
        ("1H", "1 hafta", MarketChartRange.OneWeek),
        ("1A", "1 ay", MarketChartRange.OneMonth),
        ("1Y", "1 yil", MarketChartRange.OneYear),
        ("5Y", "5 yil", MarketChartRange.FiveYears)
    ];

    public async Task<IActionResult> Index(string? q)
    {
        var stocks = await context.Stocks
            .AsNoTracking()
            .Where(stock => stock.AktifMi)
            .ToListAsync();

        var normalizedSearch = NormalizeSearchText(q);

        if (!string.IsNullOrWhiteSpace(normalizedSearch))
        {
            stocks = stocks
                .Where(stock => MatchesSearch(stock, normalizedSearch))
                .ToList();
        }

        stocks = stocks
            .OrderBy(stock => stock.HisseKodu)
            .ToList();

        var liveQuotes = await marketDataService.GetQuotesAsync(
            stocks.Select(stock => stock.HisseKodu),
            HttpContext.RequestAborted);

        var items = stocks.Select(stock =>
        {
            var hasLiveQuote = liveQuotes.TryGetValue(stock.HisseKodu, out var quote);

            return new StockListItemViewModel
            {
                Code = stock.HisseKodu,
                Name = stock.HisseAdi,
                Price = hasLiveQuote ? quote!.Price : stock.GuncelFiyat,
                WeeklyChange = hasLiveQuote ? quote!.WeeklyChange : stock.HaftalikDegisimOrani,
                Volume = hasLiveQuote && quote!.Volume > 0 ? quote.Volume : stock.IslemHacmi,
                Description = stock.Aciklama ?? string.Empty
            };
        }).ToList();

        var model = new StockListViewModel
        {
            Query = q?.Trim() ?? string.Empty,
            IsLiveData = liveQuotes.Count > 0,
            DataSourceLabel = liveQuotes.Count > 0 ? "Canli piyasa akisi" : "Yerel piyasa akisi",
            GeneratedAt = DateTime.Now,
            Items = items
        };

        return View(model);
    }

    public async Task<IActionResult> Details(string id, string range = "1A")
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return RedirectToAction(nameof(Index));
        }

        var code = id.Trim().ToUpperInvariant();
        var stock = await context.Stocks
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.AktifMi && item.HisseKodu == code);

        if (stock is null)
        {
            return NotFound();
        }

        var selectedRange = ResolveRange(range);
        var liveQuotes = await marketDataService.GetQuotesAsync([stock.HisseKodu], HttpContext.RequestAborted);
        var liveQuote = liveQuotes.TryGetValue(stock.HisseKodu, out var quote) ? quote : null;
        var history = await marketDataService.GetHistoryAsync(stock.HisseKodu, selectedRange.Range, HttpContext.RequestAborted);
        var oneYearHistory = selectedRange.Range == MarketChartRange.OneYear
            ? history
            : await marketDataService.GetHistoryAsync(stock.HisseKodu, MarketChartRange.OneYear, HttpContext.RequestAborted);
        var fiveYearHistory = selectedRange.Range == MarketChartRange.FiveYears
            ? history
            : await marketDataService.GetHistoryAsync(stock.HisseKodu, MarketChartRange.FiveYears, HttpContext.RequestAborted);
        var oneDayHistory = selectedRange.Range == MarketChartRange.OneDay
            ? history
            : await marketDataService.GetHistoryAsync(stock.HisseKodu, MarketChartRange.OneDay, HttpContext.RequestAborted);
        var currentUser = await SessionUserContext.ResolveCurrentUserAsync(context, HttpContext, allowAutoSignIn: true, HttpContext.RequestAborted);
        var currentHolding = currentUser is null
            ? null
            : await context.PortfolioItems
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.KullaniciId == currentUser.KullaniciId && item.HisseId == stock.HisseId);
        var isInWatchlist = currentUser is not null && await context.WatchlistItems
            .AsNoTracking()
            .AnyAsync(item => item.KullaniciId == currentUser.KullaniciId && item.HisseId == stock.HisseId);

        var chartPoints = history?.Points
            .Select(point => new StockDetailChartPointViewModel
            {
                Label = FormatPointLabel(point.Timestamp, selectedRange.Range),
                Price = point.Price,
                Volume = point.Volume
            })
            .ToList() ?? [];

        var latestHistoryPoint = history?.Points.LastOrDefault();
        var latestNonZeroHistoryVolume = history?.Points
            .Where(point => point.Volume > 0)
            .Select(point => point.Volume)
            .LastOrDefault();
        var currentPrice = liveQuote?.Price ?? history?.CurrentPrice ?? stock.GuncelFiyat;
        var changeRate = history?.ChangeRate ?? liveQuote?.WeeklyChange ?? stock.HaftalikDegisimOrani;
        var volume = liveQuote is not null && liveQuote.Volume > 0
            ? liveQuote.Volume
            : latestNonZeroHistoryVolume is > 0 ? latestNonZeroHistoryVolume.Value : stock.IslemHacmi;
        var periodHigh = chartPoints.Count > 0 ? chartPoints.Max(point => point.Price) : currentPrice;
        var periodLow = chartPoints.Count > 0 ? chartPoints.Min(point => point.Price) : currentPrice;
        var isLiveData = liveQuote is not null || history is not null;
        var analysisPoints = oneYearHistory?.Points.Count >= 50
            ? oneYearHistory.Points
            : history?.Points ?? [];
        var technicalSummary = BuildTechnicalSummary(
            analysisPoints,
            currentPrice,
            oneYearHistory?.ChangeRate ?? changeRate,
            fiveYearHistory?.ChangeRate ?? changeRate);
        var yearHigh = oneYearHistory?.Points.Count > 0 ? oneYearHistory.Points.Max(point => point.Price) : periodHigh;
        var yearLow = oneYearHistory?.Points.Count > 0 ? oneYearHistory.Points.Min(point => point.Price) : periodLow;
        var kapSummary = KapSummaryCatalog.GetForStock(stock, currentPrice);

        var model = new StockDetailViewModel
        {
            CurrentUserName = currentUser?.AdSoyad ?? "Kullanici",
            CashBalance = currentUser?.SanalBakiye ?? 0m,
            OwnedQuantity = currentHolding?.Adet ?? 0,
            AverageCost = currentHolding?.OrtalamaAlisFiyati ?? 0m,
            PositionMarketValue = (currentHolding?.Adet ?? 0) * currentPrice,
            PositionProfitLoss = currentHolding is null ? 0m : (currentPrice - currentHolding.OrtalamaAlisFiyati) * currentHolding.Adet,
            IsInWatchlist = isInWatchlist,
            Code = stock.HisseKodu,
            Name = stock.HisseAdi,
            Description = stock.Aciklama ?? string.Empty,
            CurrentPrice = currentPrice,
            ChangeRate = changeRate,
            Volume = volume,
            PeriodHigh = periodHigh,
            PeriodLow = periodLow,
            SelectedRangeKey = selectedRange.Key,
            SelectedRangeLabel = selectedRange.Label,
            IsLiveData = isLiveData,
            DataSourceLabel = isLiveData ? "Canli piyasa akisi" : "Yerel veri akisi",
            GeneratedAt = DateTime.Now,
            Points = chartPoints,
            TechnicalSummary = technicalSummary,
            Simulation = BuildSimulation(oneDayHistory?.Points ?? history?.Points ?? [], currentUser),
            LongTermHeadline = kapSummary.Heading,
            LongTermSummary = kapSummary.Summary,
            LongTermAnalystComment = kapSummary.AnalystComment,
            LongTermRecommendation = kapSummary.Recommendation,
            LongTermTargetPrice = kapSummary.TargetPrice,
            LongTermTargetReturn = kapSummary.TargetReturn,
            LongTermMetrics = kapSummary.Metrics,
            LongTermChecklist = kapSummary.Checklist,
            RangeOptions = ChartRanges.Select(option => new StockRangeOptionViewModel
            {
                Key = option.Key,
                Label = option.Label,
                IsSelected = string.Equals(option.Key, selectedRange.Key, StringComparison.OrdinalIgnoreCase)
            }).ToList()
        };

        return View(model);
    }

    private static (string Key, string Label, MarketChartRange Range) ResolveRange(string? range)
    {
        foreach (var option in ChartRanges)
        {
            if (string.Equals(option.Key, range, StringComparison.OrdinalIgnoreCase))
            {
                return option;
            }
        }

        return ChartRanges[2];
    }

    private static string FormatPointLabel(DateTime timestamp, MarketChartRange range)
    {
        var culture = CultureInfo.GetCultureInfo("tr-TR");

        return range switch
        {
            MarketChartRange.OneDay => timestamp.ToString("HH:mm", culture),
            MarketChartRange.OneWeek => timestamp.ToString("d MMM", culture),
            MarketChartRange.OneMonth => timestamp.ToString("d MMM", culture),
            MarketChartRange.OneYear => timestamp.ToString("MMM yy", culture),
            MarketChartRange.FiveYears => timestamp.ToString("yyyy", culture),
            _ => timestamp.ToString("g", culture)
        };
    }

    private static bool MatchesSearch(Stock stock, string normalizedSearch)
    {
        var normalizedCode = NormalizeSearchText(stock.HisseKodu);
        var normalizedName = NormalizeSearchText(stock.HisseAdi);
        var combined = $"{normalizedCode}{normalizedName}";

        return normalizedCode.Contains(normalizedSearch, StringComparison.Ordinal)
            || normalizedName.Contains(normalizedSearch, StringComparison.Ordinal)
            || combined.Contains(normalizedSearch, StringComparison.Ordinal);
    }

    private static string NormalizeSearchText(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var normalized = value.Trim().ToUpperInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);

        foreach (var character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(character))
            {
                builder.Append(character);
            }
        }

        return builder.ToString();
    }

    private static StockTechnicalSummaryViewModel BuildTechnicalSummary(
        IReadOnlyList<MarketHistoryPoint> points,
        decimal currentPrice,
        decimal oneYearChange,
        decimal fiveYearChange)
    {
        var prices = points.Select(point => point.Price).ToList();
        var recentPrices = prices.Count >= 30 ? prices.TakeLast(30).ToList() : prices;
        var recentVolumes = points.Count >= 20 ? points.TakeLast(20).Select(point => point.Volume).ToList() : points.Select(point => point.Volume).ToList();
        var sma20 = CalculateSimpleMovingAverage(prices, 20);
        var sma50 = CalculateSimpleMovingAverage(prices, 50);
        var rsi14 = CalculateRsi(prices, 14);
        var support = recentPrices.Count > 0 ? recentPrices.Min() : currentPrice;
        var resistance = recentPrices.Count > 0 ? recentPrices.Max() : currentPrice;
        var periodHigh = prices.Count > 0 ? prices.Max() : currentPrice;
        var periodLow = prices.Count > 0 ? prices.Min() : currentPrice;
        var bandPosition = periodHigh > periodLow
            ? ((currentPrice - periodLow) / (periodHigh - periodLow)) * 100m
            : 50m;
        var volatility30 = CalculateVolatility(recentPrices);
        var averageVolume20 = recentVolumes.Count > 0 ? recentVolumes.Average() : 0m;
        var (signalTitle, signalDescription, signalTone) = DetermineSignal(currentPrice, rsi14, sma20, sma50, oneYearChange);

        return new StockTechnicalSummaryViewModel
        {
            SignalTitle = signalTitle,
            SignalDescription = signalDescription,
            SignalTone = signalTone,
            Rsi14 = rsi14,
            Sma20 = sma20,
            Sma50 = sma50,
            SupportLevel = support,
            ResistanceLevel = resistance,
            Volatility30 = volatility30,
            AverageVolume20 = averageVolume20,
            OneYearChange = oneYearChange,
            FiveYearChange = fiveYearChange,
            BandPosition = bandPosition
        };
    }

    private static StockSimulationViewModel BuildSimulation(IReadOnlyList<MarketHistoryPoint> points, Models.User? currentUser)
    {
        return new StockSimulationViewModel
        {
            TraderName = currentUser?.AdSoyad ?? "Aktif kullanici",
            StartingBalance = currentUser?.SanalBakiye ?? 100000m,
            DurationMinutes = 5,
            StepIntervalMs = 5000,
            SessionLabel = "10:00 - 18:00 borsa seansi 5 dakikalik hizli akisa sikistirildi",
            Points = BuildSimulationPoints(points, 60)
        };
    }

    private static List<StockSimulationPointViewModel> BuildSimulationPoints(IReadOnlyList<MarketHistoryPoint> points, int targetCount)
    {
        if (points.Count == 0)
        {
            return [];
        }

        var source = points.Count > 24
            ? points.TakeLast(24).ToList()
            : points.ToList();

        if (source.Count == 1)
        {
            source.Add(new MarketHistoryPoint(source[0].Timestamp.AddMinutes(5), source[0].Price, source[0].Volume));
        }

        var simulationPoints = new List<StockSimulationPointViewModel>(targetCount);
        var marketOpen = new TimeSpan(10, 0, 0);
        var marketClose = new TimeSpan(18, 0, 0);
        var totalMarketMinutes = (marketClose - marketOpen).TotalMinutes;

        for (var index = 0; index < targetCount; index++)
        {
            var scaledIndex = (double)index * (source.Count - 1) / Math.Max(1, targetCount - 1);
            var lowerIndex = (int)Math.Floor(scaledIndex);
            var upperIndex = (int)Math.Ceiling(scaledIndex);
            var ratio = scaledIndex - lowerIndex;

            var lowerPoint = source[lowerIndex];
            var upperPoint = source[upperIndex];
            var price = Interpolate(lowerPoint.Price, upperPoint.Price, ratio);
            var volume = Interpolate(lowerPoint.Volume, upperPoint.Volume, ratio);
            var minuteOffset = totalMarketMinutes * index / Math.Max(1, targetCount - 1);
            var marketClock = marketOpen.Add(TimeSpan.FromMinutes(minuteOffset));

            simulationPoints.Add(new StockSimulationPointViewModel
            {
                Label = marketClock.ToString(@"hh\:mm"),
                Price = price,
                Volume = volume
            });
        }

        return simulationPoints;
    }

    private static decimal Interpolate(decimal start, decimal end, double ratio)
    {
        return start + ((decimal)ratio * (end - start));
    }

    private static List<StockInsightMetricViewModel> BuildLongTermMetrics(
        StockTechnicalSummaryViewModel technicalSummary,
        decimal yearHigh,
        decimal yearLow,
        decimal currentPrice)
    {
        return
        [
            new StockInsightMetricViewModel { Label = "RSI 14", Value = technicalSummary.Rsi14.ToString("N1"), Tone = technicalSummary.SignalTone },
            new StockInsightMetricViewModel { Label = "20 Gun Ort.", Value = $"{technicalSummary.Sma20:N2} TL", Tone = currentPrice >= technicalSummary.Sma20 ? "positive" : "negative" },
            new StockInsightMetricViewModel { Label = "50 Gun Ort.", Value = $"{technicalSummary.Sma50:N2} TL", Tone = currentPrice >= technicalSummary.Sma50 ? "positive" : "negative" },
            new StockInsightMetricViewModel { Label = "Destek", Value = $"{technicalSummary.SupportLevel:N2} TL", Tone = "neutral" },
            new StockInsightMetricViewModel { Label = "Direnc", Value = $"{technicalSummary.ResistanceLevel:N2} TL", Tone = "neutral" },
            new StockInsightMetricViewModel { Label = "30 Gun Oynaklik", Value = $"{technicalSummary.Volatility30:N2}%", Tone = technicalSummary.Volatility30 >= 4 ? "warning" : "positive" },
            new StockInsightMetricViewModel { Label = "20 Gun Ort. Hacim", Value = $"{(technicalSummary.AverageVolume20 / 1000000m):N2} Mn", Tone = "neutral" },
            new StockInsightMetricViewModel { Label = "1 Yil Getiri", Value = $"{technicalSummary.OneYearChange:+0.00;-0.00;0.00}%", Tone = technicalSummary.OneYearChange >= 0 ? "positive" : "negative" },
            new StockInsightMetricViewModel { Label = "5 Yil Getiri", Value = $"{technicalSummary.FiveYearChange:+0.00;-0.00;0.00}%", Tone = technicalSummary.FiveYearChange >= 0 ? "positive" : "negative" },
            new StockInsightMetricViewModel { Label = "52 Hafta Bandi", Value = $"{yearLow:N2} / {yearHigh:N2} TL", Tone = "neutral" },
            new StockInsightMetricViewModel { Label = "Band Konumu", Value = $"%{technicalSummary.BandPosition:N0}", Tone = technicalSummary.BandPosition >= 70 ? "warning" : technicalSummary.BandPosition >= 40 ? "positive" : "neutral" }
        ];
    }

    private static string BuildLongTermSummary(
        Stock stock,
        StockTechnicalSummaryViewModel technicalSummary,
        decimal yearHigh,
        decimal yearLow)
    {
        var sectorSummary = GetKapSectorSummary(stock);
        return $"KAP bilgisi ozetinde {stock.HisseAdi} icin {sectorSummary} Teknik tarafta fiyat 52 haftalik bandin %{technicalSummary.BandPosition:N0} seviyesinde ve {(technicalSummary.Sma20 >= technicalSummary.Sma50 ? "20 gunluk ortalama 50 gunlugun ustunde kalarak trendi destekliyor" : "orta vadeli trend hala teyit bekliyor")}. Bu alan, son ceyrek raporunu tek tek acmadan once hangi basliklara bakilacagini hizlica gormek icin kullanilabilir.";
    }

    private static List<string> BuildLongTermChecklist(Stock stock, StockTechnicalSummaryViewModel technicalSummary)
    {
        var sectorBullets = GetKapChecklistBullets(stock);

        return
        [
            sectorBullets.Item1,
            sectorBullets.Item2,
            $"RSI {technicalSummary.Rsi14:N1} seviyesinde; momentum kararini 20 ve 50 gunluk ortalama yapisiyla birlikte oku.",
            $"Likidite tarafinda son 20 gunluk ortalama hacim {(technicalSummary.AverageVolume20 / 1000000m):N2} Mn seviyesinde; KAP aciklamasindaki operasyonel ton ile fiyat davranisini birlikte karsilastir.",
            "Bu alan KAP bildirimlerinin ozet yorum panelidir; nihai karar icin son finansal tablo ve faaliyet raporu mutlaka ayrica acilmalidir."
        ];
    }

    private static string GetKapSectorSummary(Stock stock)
    {
        var text = (stock.Aciklama ?? string.Empty).ToLowerInvariant();

        if (text.Contains("perakende"))
        {
            return "son ceyrek degerlendirmesinde ciro buyumesi, magaza verimliligi ve operasyonel marj korunumu temel okunacak alanlar olarak one cikiyor.";
        }

        if (text.Contains("bankac"))
        {
            return "son ceyrek tarafinda kredi buyumesi, net faiz marji ve aktif kalite gorunumu ana KAP okumasi basliklari arasinda yer aliyor.";
        }

        if (text.Contains("havac") || text.Contains("ulas"))
        {
            return "son ceyrekte yolcu talebi, doluluk, birim gelir ve operasyonel gider dengesi KAP okumasi icin kritik sinyaller veriyor.";
        }

        if (text.Contains("telekom"))
        {
            return "abone buyumesi, ARPU ivmesi ve nakit yaratma kapasitesi son ceyrek KAP notlarinda izlenmesi gereken ana ekseni olusturuyor.";
        }

        if (text.Contains("enerji") || text.Contains("rafineri") || text.Contains("petrokimya"))
        {
            return "kapasite kullanimi, urun marjlari ve yatirim harcamalari son ceyrek KAP ozetinde odaklanilacak basliklari olusturuyor.";
        }

        return "son ceyrek tarafinda satis buyumesi, karlilik kalitesi ve nakit akisinin korunup korunmadigi ilk bakilacak KAP basliklari arasinda yer aliyor.";
    }

    private static (string Item1, string Item2) GetKapChecklistBullets(Stock stock)
    {
        var text = (stock.Aciklama ?? string.Empty).ToLowerInvariant();

        if (text.Contains("perakende"))
        {
            return (
                $"{stock.HisseAdi} icin KAP ozetinde son ceyrekte magaza buyumesi ile ayni magazadaki satis temposunun korunup korunmadigini kontrol et.",
                "Brut marj ve faaliyet marji korunuyorsa buyume daha saglikli okunur; marj zayifliyorsa fiyat performansi tek basina yeterli sayilmaz.");
        }

        if (text.Contains("bankac"))
        {
            return (
                $"{stock.HisseAdi} icin KAP ozetinde net faiz marji, ucret komisyon dengesi ve takipteki kredi gorunumu ilk iki baslik olmali.",
                "Sermaye yeterliligi ve karlilik birlikte gucluyse uzun vade hikayesi daha inandirici hale gelir.");
        }

        if (text.Contains("havac") || text.Contains("ulas"))
        {
            return (
                $"{stock.HisseAdi} icin KAP ozetinde yolcu sayisi, doluluk ve birim gelir tarafinin onceki doneme gore nasil degistigine bak.",
                "Akaryakit gideri ve operasyonel marj birlikte yorumlanmali; hacim artisi tek basina yeterli olmayabilir.");
        }

        return (
            $"{stock.HisseAdi} icin KAP ozetinde son ceyrekte satis buyumesi ile net kar kalitesinin ayni yone gidip gitmedigini kontrol et.",
            "Yonetimin yatirim, borcluluk ve nakit akisi dili gucluyse teknik taraftaki toparlanma daha anlamli hale gelir.");
    }

    private static decimal CalculateSimpleMovingAverage(IReadOnlyList<decimal> prices, int period)
    {
        if (prices.Count == 0)
        {
            return 0m;
        }

        var window = prices.Count >= period ? prices.TakeLast(period) : prices;
        return window.Average();
    }

    private static decimal CalculateRsi(IReadOnlyList<decimal> prices, int period)
    {
        if (prices.Count <= period)
        {
            return 50m;
        }

        decimal gains = 0m;
        decimal losses = 0m;

        for (var index = prices.Count - period; index < prices.Count; index++)
        {
            var previous = prices[index - 1];
            var current = prices[index];
            var change = current - previous;

            if (change >= 0)
            {
                gains += change;
            }
            else
            {
                losses -= change;
            }
        }

        var averageGain = gains / period;
        var averageLoss = losses / period;

        if (averageLoss == 0)
        {
            return 100m;
        }

        var rs = averageGain / averageLoss;
        return 100m - (100m / (1m + rs));
    }

    private static decimal CalculateVolatility(IReadOnlyList<decimal> prices)
    {
        if (prices.Count <= 1)
        {
            return 0m;
        }

        var returns = new List<double>();

        for (var index = 1; index < prices.Count; index++)
        {
            if (prices[index - 1] <= 0)
            {
                continue;
            }

            returns.Add((double)((prices[index] - prices[index - 1]) / prices[index - 1] * 100m));
        }

        if (returns.Count == 0)
        {
            return 0m;
        }

        var average = returns.Average();
        var variance = returns.Average(value => Math.Pow(value - average, 2));
        return (decimal)Math.Sqrt(variance);
    }

    private static (string Title, string Description, string Tone) DetermineSignal(
        decimal currentPrice,
        decimal rsi14,
        decimal sma20,
        decimal sma50,
        decimal oneYearChange)
    {
        if (currentPrice >= sma20 && sma20 >= sma50 && rsi14 is >= 55m and <= 70m)
        {
            return ("Guclu al", "Fiyat ortalamalarin ustunde ve momentum kontrollu bicimde yukari.", "positive");
        }

        if (currentPrice >= sma20 && sma20 >= sma50 && rsi14 > 70m)
        {
            return ("Momentum guclu", "Trend yukari ancak RSI asiri isinma bolgesine yaklasti; kademeli karar daha saglikli.", "warning");
        }

        if (currentPrice < sma20 && sma20 < sma50 && rsi14 < 45m)
        {
            return ("Temkinli izle", "Kisa ve orta vadeli ortalamalar zayif; yeni alim icin teyit beklemek daha guvenli.", "negative");
        }

        if (oneYearChange > 0)
        {
            return ("Izle ve kolla", "Trend tamamen bozulmus degil; destek ve hacim teyidiyle pozisyon dusunulebilir.", "neutral");
        }

        return ("Notr", "Karar oncesi fiyatin destek bolgesinde nasil davrandigini ve haber akisina etkisini izle.", "neutral");
    }
}