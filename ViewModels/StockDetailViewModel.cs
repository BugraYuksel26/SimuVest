namespace SimuVest.ViewModels;

public class StockDetailViewModel
{
    public string CurrentUserName { get; set; } = string.Empty;

    public decimal CashBalance { get; set; }

    public int OwnedQuantity { get; set; }

    public decimal AverageCost { get; set; }

    public decimal PositionMarketValue { get; set; }

    public decimal PositionProfitLoss { get; set; }

    public bool IsInWatchlist { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal CurrentPrice { get; set; }

    public decimal ChangeRate { get; set; }

    public decimal Volume { get; set; }

    public decimal PeriodHigh { get; set; }

    public decimal PeriodLow { get; set; }

    public string SelectedRangeKey { get; set; } = string.Empty;

    public string SelectedRangeLabel { get; set; } = string.Empty;

    public bool IsLiveData { get; set; }

    public string DataSourceLabel { get; set; } = string.Empty;

    public DateTime GeneratedAt { get; set; }

    public List<StockRangeOptionViewModel> RangeOptions { get; set; } = [];

    public List<StockDetailChartPointViewModel> Points { get; set; } = [];

    public StockTechnicalSummaryViewModel TechnicalSummary { get; set; } = new();

    public StockSimulationViewModel Simulation { get; set; } = new();

    public string LongTermHeadline { get; set; } = string.Empty;

    public string LongTermSummary { get; set; } = string.Empty;

    public string LongTermAnalystComment { get; set; } = string.Empty;

    public string LongTermRecommendation { get; set; } = string.Empty;

    public decimal LongTermTargetPrice { get; set; }

    public decimal LongTermTargetReturn { get; set; }

    public List<StockInsightMetricViewModel> LongTermMetrics { get; set; } = [];

    public List<string> LongTermChecklist { get; set; } = [];
}

public class StockRangeOptionViewModel
{
    public string Key { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public bool IsSelected { get; set; }
}

public class StockDetailChartPointViewModel
{
    public string Label { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public decimal Volume { get; set; }
}

public class StockTechnicalSummaryViewModel
{
    public string SignalTitle { get; set; } = string.Empty;

    public string SignalDescription { get; set; } = string.Empty;

    public string SignalTone { get; set; } = "neutral";

    public decimal Rsi14 { get; set; }

    public decimal Sma20 { get; set; }

    public decimal Sma50 { get; set; }

    public decimal SupportLevel { get; set; }

    public decimal ResistanceLevel { get; set; }

    public decimal Volatility30 { get; set; }

    public decimal AverageVolume20 { get; set; }

    public decimal OneYearChange { get; set; }

    public decimal FiveYearChange { get; set; }

    public decimal BandPosition { get; set; }
}

public class StockSimulationViewModel
{
    public string TraderName { get; set; } = string.Empty;

    public decimal StartingBalance { get; set; }

    public int DurationMinutes { get; set; }

    public int StepIntervalMs { get; set; }

    public string SessionLabel { get; set; } = string.Empty;

    public List<StockSimulationPointViewModel> Points { get; set; } = [];
}

public class StockSimulationPointViewModel
{
    public string Label { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public decimal Volume { get; set; }
}

public class StockInsightMetricViewModel
{
    public string Label { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;

    public string Tone { get; set; } = "neutral";
}