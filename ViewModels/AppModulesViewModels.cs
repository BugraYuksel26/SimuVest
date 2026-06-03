using System.ComponentModel.DataAnnotations;

namespace SimuVest.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "E-posta gerekli.")]
    [EmailAddress(ErrorMessage = "Gecerli bir e-posta gir.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sifre gerekli.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public List<QuickAccountViewModel> QuickAccounts { get; set; } = [];
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Ad soyad gerekli.")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta gerekli.")]
    [EmailAddress(ErrorMessage = "Gecerli bir e-posta gir.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sifre gerekli.")]
    [StringLength(255, MinimumLength = 6, ErrorMessage = "Sifre en az 6 karakter olmali.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

public class ProfileViewModel
{
    public int UserId { get; set; }

    [Required(ErrorMessage = "Ad soyad gerekli.")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta gerekli.")]
    [EmailAddress(ErrorMessage = "Gecerli bir e-posta gir.")]
    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public decimal Balance { get; set; }

    public DateTime CreatedAt { get; set; }

    public int PortfolioCount { get; set; }

    public int WatchlistCount { get; set; }
}

public record QuickAccountViewModel(int UserId, string FullName, string Email, string Role, decimal Balance);

public class DashboardViewModel
{
    public string UserName { get; set; } = string.Empty;

    public decimal CashBalance { get; set; }

    public decimal PortfolioValue { get; set; }

    public decimal TotalEquity { get; set; }

    public decimal ProfitLoss { get; set; }

    public int PositionCount { get; set; }

    public int WatchlistCount { get; set; }

    public List<DashboardHoldingViewModel> TopHoldings { get; set; } = [];

    public List<DashboardTransactionViewModel> RecentTransactions { get; set; } = [];

    public List<DashboardWatchlistViewModel> WatchlistPreview { get; set; } = [];
}

public record DashboardHoldingViewModel(string Code, string Name, int Quantity, decimal LastPrice, decimal MarketValue, decimal ProfitLoss, decimal ProfitLossRate);

public record DashboardTransactionViewModel(string Code, string Name, string Type, int Quantity, decimal Price, decimal Total, DateTime OccurredAt);

public record DashboardWatchlistViewModel(string Code, string Name, decimal Price, decimal ChangeRate);

public class PortfolioPageViewModel
{
    public string UserName { get; set; } = string.Empty;

    public decimal CashBalance { get; set; }

    public decimal PortfolioValue { get; set; }

    public decimal TotalEquity { get; set; }

    public decimal ProfitLoss { get; set; }

    public List<PortfolioHoldingViewModel> Holdings { get; set; } = [];
}

public class PortfolioHoldingViewModel
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal AveragePrice { get; set; }

    public decimal LastPrice { get; set; }

    public decimal CostBasis { get; set; }

    public decimal MarketValue { get; set; }

    public decimal ProfitLoss { get; set; }

    public decimal ProfitLossRate { get; set; }
}

public class TransactionsPageViewModel
{
    public string UserName { get; set; } = string.Empty;

    public string Filter { get; set; } = string.Empty;

    public List<TransactionRowViewModel> Items { get; set; } = [];
}

public record TransactionRowViewModel(string Code, string Name, string Type, int Quantity, decimal Price, decimal Total, DateTime OccurredAt);

public class WatchlistPageViewModel
{
    public string UserName { get; set; } = string.Empty;

    public int Count { get; set; }

    public List<WatchlistRowViewModel> Items { get; set; } = [];
}

public class WatchlistRowViewModel
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public decimal ChangeRate { get; set; }

    public decimal Volume { get; set; }

    public DateTime AddedAt { get; set; }
}

public class MarketSummaryPageViewModel
{
    public DateTime GeneratedAt { get; set; }

    public bool IsLiveData { get; set; }

    public string DataSourceLabel { get; set; } = string.Empty;

    public List<MarketHeadlineViewModel> Headlines { get; set; } = [];

    public List<MarketSummaryRowViewModel> TopGainers { get; set; } = [];

    public List<MarketSummaryRowViewModel> TopLosers { get; set; } = [];

    public List<MarketSummaryRowViewModel> HighestVolume { get; set; } = [];
}

public record MarketHeadlineViewModel(string Title, string Value, string Description);

public record MarketSummaryRowViewModel(string Code, string Name, decimal Price, decimal ChangeRate, decimal Volume);

public class ContactPageViewModel
{
    [Required(ErrorMessage = "Ad soyad gerekli.")]
    [StringLength(100)]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta gerekli.")]
    [EmailAddress(ErrorMessage = "Gecerli bir e-posta gir.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konu gerekli.")]
    [StringLength(150)]
    public string Konu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mesaj gerekli.")]
    public string Mesaj { get; set; } = string.Empty;

    public string WhatsAppNumber { get; set; } = string.Empty;
}

public class AdminDashboardViewModel
{
    public string AdminName { get; set; } = string.Empty;

    public int TotalUsers { get; set; }

    public int ActiveStocks { get; set; }

    public int UnreadMessages { get; set; }

    public decimal TotalVirtualBalance { get; set; }

    public List<AdminUserRowViewModel> Users { get; set; } = [];

    public List<AdminStockRowViewModel> Stocks { get; set; } = [];

    public List<AdminMessageRowViewModel> Messages { get; set; } = [];
}

public record AdminUserRowViewModel(int UserId, string FullName, string Email, string Role, decimal Balance, bool IsActive, DateTime CreatedAt);

public record AdminStockRowViewModel(int StockId, string Code, string Name, decimal Price, decimal ChangeRate, decimal Volume, bool IsActive);

public record AdminMessageRowViewModel(int MessageId, string FullName, string Email, string Subject, string Message, DateTime SentAt, bool IsRead);