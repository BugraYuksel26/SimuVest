using System.ComponentModel.DataAnnotations;

namespace SimuVest.Models;

public class User
{
    [Key]
    public int KullaniciId { get; set; }

    [Required]
    [StringLength(100)]
    public string AdSoyad { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    public string SifreHash { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Rol { get; set; } = "Kullanici";

    public decimal SanalBakiye { get; set; } = 100000m;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public bool AktifMi { get; set; } = true;

    public List<PortfolioItem> PortfolioItems { get; set; } = [];
    public List<Transaction> Transactions { get; set; } = [];
    public List<WatchlistItem> WatchlistItems { get; set; } = [];
}