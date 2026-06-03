using System.Globalization;
using System.Text.Json;

namespace SimuVest.Services;

public class YahooMarketDataService(HttpClient httpClient) : IMarketDataService
{
    private static readonly IReadOnlyDictionary<MarketChartRange, (string Interval, string Range)> RangeMappings =
        new Dictionary<MarketChartRange, (string Interval, string Range)>
        {
            [MarketChartRange.OneDay] = ("5m", "1d"),
            [MarketChartRange.OneWeek] = ("1h", "5d"),
            [MarketChartRange.OneMonth] = ("1d", "1mo"),
            [MarketChartRange.OneYear] = ("1d", "1y"),
            [MarketChartRange.FiveYears] = ("1wk", "5y")
        };

    public async Task<IReadOnlyDictionary<string, LiveMarketQuote>> GetQuotesAsync(IEnumerable<string> symbols, CancellationToken cancellationToken = default)
    {
        var quotes = new Dictionary<string, LiveMarketQuote>(StringComparer.OrdinalIgnoreCase);

        foreach (var symbol in symbols.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var quote = await TryGetQuoteAsync(symbol, cancellationToken);
            if (quote is not null)
            {
                quotes[symbol] = quote;
            }
        }

        return quotes;
    }

    public async Task<MarketHistorySnapshot?> GetHistoryAsync(string symbol, MarketChartRange range, CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await TryGetChartResultAsync(symbol, range, cancellationToken);
            if (result is null)
            {
                return null;
            }

            var meta = result.Value.Meta;
            var quote = result.Value.Quote;
            var timestamps = result.Value.Timestamps;

            var regularMarketPrice = GetDecimal(meta, "regularMarketPrice");
            var closes = GetNullableDecimalArray(quote, "close");
            var volumes = GetNullableDecimalArray(quote, "volume");

            var points = BuildHistoryPoints(timestamps, closes, volumes);
            if (points.Count == 0)
            {
                return null;
            }

            var firstPrice = points.First().Price;
            var lastPrice = regularMarketPrice > 0 ? regularMarketPrice : points.Last().Price;
            var changeRate = firstPrice > 0
                ? ((lastPrice - firstPrice) / firstPrice) * 100m
                : 0m;

            return new MarketHistorySnapshot(symbol, range, lastPrice, changeRate, points);
        }
        catch
        {
            return null;
        }
    }

    private async Task<LiveMarketQuote?> TryGetQuoteAsync(string symbol, CancellationToken cancellationToken)
    {
        try
        {
            var result = await TryGetChartResultAsync(symbol, MarketChartRange.OneWeek, cancellationToken);
            if (result is null)
            {
                return null;
            }

            var meta = result.Value.Meta;
            var quote = result.Value.Quote;

            var regularMarketPrice = GetDecimal(meta, "regularMarketPrice");
            var closes = GetNullableDecimalArray(quote, "close")
                .Where(value => value.HasValue)
                .Select(value => value!.Value)
                .ToList();
            var volumes = GetNullableDecimalArray(quote, "volume")
                .Where(value => value.HasValue)
                .Select(value => value!.Value)
                .ToList();

            var firstClose = closes.FirstOrDefault();
            var lastClose = regularMarketPrice > 0 ? regularMarketPrice : closes.LastOrDefault();

            if (lastClose <= 0)
            {
                return null;
            }

            var weeklyChange = firstClose > 0
                ? ((lastClose - firstClose) / firstClose) * 100m
                : 0m;

            return new LiveMarketQuote(symbol, lastClose, weeklyChange, volumes.LastOrDefault());
        }
        catch
        {
            return null;
        }
    }

    private static decimal GetDecimal(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return 0m;
        }

        return property.ValueKind switch
        {
            JsonValueKind.Number => decimal.Parse(property.GetRawText(), CultureInfo.InvariantCulture),
            JsonValueKind.String when decimal.TryParse(property.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var value) => value,
            _ => 0m
        };
    }

    private async Task<(JsonElement Meta, JsonElement Quote, List<long> Timestamps)?> TryGetChartResultAsync(
        string symbol,
        MarketChartRange range,
        CancellationToken cancellationToken)
    {
        var requestUri = CreateChartRequestUri(symbol, range);

        using var request = new HttpRequestMessage(HttpMethod.Get, requestUri);
        request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0");

        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(responseStream, cancellationToken: cancellationToken);

        if (!document.RootElement.TryGetProperty("chart", out var chart) ||
            !chart.TryGetProperty("result", out var results) ||
            results.ValueKind != JsonValueKind.Array ||
            results.GetArrayLength() == 0)
        {
            return null;
        }

        var result = results[0];
        var meta = result.GetProperty("meta");
        var quote = result.GetProperty("indicators").GetProperty("quote")[0];
        var timestamps = GetLongArray(result, "timestamp");

        return (meta.Clone(), quote.Clone(), timestamps);
    }

    private static string CreateChartRequestUri(string symbol, MarketChartRange range)
    {
        var mapping = RangeMappings[range];
        return $"https://query1.finance.yahoo.com/v8/finance/chart/{symbol}.IS?interval={mapping.Interval}&range={mapping.Range}";
    }

    private static List<MarketHistoryPoint> BuildHistoryPoints(
        IReadOnlyList<long> timestamps,
        IReadOnlyList<decimal?> closes,
        IReadOnlyList<decimal?> volumes)
    {
        var count = Math.Min(timestamps.Count, closes.Count);
        var points = new List<MarketHistoryPoint>(count);

        for (var index = 0; index < count; index++)
        {
            var price = closes[index];
            if (!price.HasValue || price.Value <= 0)
            {
                continue;
            }

            var volume = index < volumes.Count && volumes[index].HasValue
                ? volumes[index]!.Value
                : 0m;

            var timestamp = DateTimeOffset.FromUnixTimeSeconds(timestamps[index]).LocalDateTime;
            points.Add(new MarketHistoryPoint(timestamp, price.Value, volume));
        }

        return points;
    }

    private static List<long> GetLongArray(JsonElement element, string propertyName)
    {
        var values = new List<long>();
        if (!element.TryGetProperty(propertyName, out var property) || property.ValueKind != JsonValueKind.Array)
        {
            return values;
        }

        foreach (var item in property.EnumerateArray())
        {
            if (item.ValueKind == JsonValueKind.Number && item.TryGetInt64(out var value))
            {
                values.Add(value);
            }
        }

        return values;
    }

    private static List<decimal?> GetNullableDecimalArray(JsonElement element, string propertyName)
    {
        var values = new List<decimal?>();
        if (!element.TryGetProperty(propertyName, out var property) || property.ValueKind != JsonValueKind.Array)
        {
            return values;
        }

        foreach (var item in property.EnumerateArray())
        {
            if (item.ValueKind == JsonValueKind.Number)
            {
                values.Add(decimal.Parse(item.GetRawText(), CultureInfo.InvariantCulture));
                continue;
            }

            values.Add(null);
        }

        return values;
    }
}