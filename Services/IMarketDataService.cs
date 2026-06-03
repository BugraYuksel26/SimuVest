namespace SimuVest.Services;

public interface IMarketDataService
{
    Task<IReadOnlyDictionary<string, LiveMarketQuote>> GetQuotesAsync(IEnumerable<string> symbols, CancellationToken cancellationToken = default);

    Task<MarketHistorySnapshot?> GetHistoryAsync(string symbol, MarketChartRange range, CancellationToken cancellationToken = default);
}

public record LiveMarketQuote(string Symbol, decimal Price, decimal WeeklyChange, decimal Volume);

public enum MarketChartRange
{
    OneDay,
    OneWeek,
    OneMonth,
    OneYear,
    FiveYears
}

public record MarketHistorySnapshot(
    string Symbol,
    MarketChartRange Range,
    decimal CurrentPrice,
    decimal ChangeRate,
    IReadOnlyList<MarketHistoryPoint> Points);

public record MarketHistoryPoint(DateTime Timestamp, decimal Price, decimal Volume);