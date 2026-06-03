using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimuVest.Models;

public class WatchlistItem
{
    [Key]
    public int IzlemeId { get; set; }

    [ForeignKey(nameof(User))]
    public int KullaniciId { get; set; }

    [ForeignKey(nameof(Stock))]
    public int HisseId { get; set; }

    public DateTime EklenmeTarihi { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public Stock? Stock { get; set; }
}