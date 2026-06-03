using System.ComponentModel.DataAnnotations;

namespace SimuVest.Models;

public class ContactMessage
{
    [Key]
    public int MesajId { get; set; }

    [Required]
    [StringLength(100)]
    public string AdSoyad { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Konu { get; set; } = string.Empty;

    [Required]
    public string Mesaj { get; set; } = string.Empty;

    public DateTime GonderimTarihi { get; set; } = DateTime.UtcNow;

    public bool OkunduMu { get; set; }
}