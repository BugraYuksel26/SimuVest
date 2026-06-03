namespace SimuVest.ViewModels;

public class HomePageViewModel
{
    public DateTime GeneratedAt { get; set; }

    public bool IsLiveData { get; set; }

    public string DataSourceLabel { get; set; } = string.Empty;

    public List<HomeStockCardViewModel> FeaturedStocks { get; set; } = [];

    public List<HomeMiniStockViewModel> TopGainers { get; set; } = [];

    public List<HomeMiniStockViewModel> TopLosers { get; set; } = [];

    public List<HomeHighlightViewModel> MarketHighlights { get; set; } = [];
}

public class HomeStockCardViewModel
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public decimal WeeklyChange { get; set; }

    public decimal Volume { get; set; }
}

public record HomeMiniStockViewModel(string Code, string Name, decimal Price, decimal WeeklyChange);

public record HomeHighlightViewModel(string Title, string Value, string Description);