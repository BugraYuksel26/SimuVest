using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimuVest.Models;

public class Transaction
{
    [Key]
    public int IslemId { get; set; }

    [ForeignKey(nameof(User))]
    public int KullaniciId { get; set; }

    [ForeignKey(nameof(Stock))]
    public int HisseId { get; set; }

    [Required]
    [StringLength(10)]
    public string IslemTuru { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Adet { get; set; }

    public decimal IslemFiyati { get; set; }

    public decimal ToplamTutar { get; set; }

    public DateTime IslemTarihi { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public Stock? Stock { get; set; }
}