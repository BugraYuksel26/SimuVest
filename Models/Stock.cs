using System.ComponentModel.DataAnnotations;

namespace SimuVest.Models;

public class Stock
{
    [Key]
    public int HisseId { get; set; }

    [Required]
    [StringLength(20)]
    public string HisseKodu { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string HisseAdi { get; set; } = string.Empty;

    public decimal GuncelFiyat { get; set; }

    public decimal HaftalikDegisimOrani { get; set; }

    public decimal IslemHacmi { get; set; }

    [StringLength(500)]
    public string? Aciklama { get; set; }

    public bool AktifMi { get; set; } = true;

    public List<PortfolioItem> PortfolioItems { get; set; } = [];
    public List<Transaction> Transactions { get; set; } = [];
    public List<WatchlistItem> WatchlistItems { get; set; } = [];
}