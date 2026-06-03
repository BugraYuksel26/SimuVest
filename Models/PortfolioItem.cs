using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimuVest.Models;

public class PortfolioItem
{
    [Key]
    public int PortfoyId { get; set; }

    [ForeignKey(nameof(User))]
    public int KullaniciId { get; set; }

    [ForeignKey(nameof(Stock))]
    public int HisseId { get; set; }

    [Range(0, int.MaxValue)]
    public int Adet { get; set; }

    public decimal OrtalamaAlisFiyati { get; set; }

    public DateTime SonGuncellemeTarihi { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public Stock? Stock { get; set; }
}