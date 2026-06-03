namespace SimuVest.ViewModels;

public class StockListViewModel
{
    public string Query { get; set; } = string.Empty;

    public bool IsLiveData { get; set; }

    public string DataSourceLabel { get; set; } = string.Empty;

    public DateTime GeneratedAt { get; set; }

    public List<StockListItemViewModel> Items { get; set; } = [];
}

public class StockListItemViewModel
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public decimal WeeklyChange { get; set; }

    public decimal Volume { get; set; }

    public string Description { get; set; } = string.Empty;
}