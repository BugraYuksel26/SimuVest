using Microsoft.EntityFrameworkCore;
using SimuVest.Models;

namespace SimuVest.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
	public DbSet<User> Users => Set<User>();
	public DbSet<Stock> Stocks => Set<Stock>();
	public DbSet<PortfolioItem> PortfolioItems => Set<PortfolioItem>();
	public DbSet<Transaction> Transactions => Set<Transaction>();
	public DbSet<WatchlistItem> WatchlistItems => Set<WatchlistItem>();
	public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<User>()
			.HasIndex(user => user.Email)
			.IsUnique();

		modelBuilder.Entity<Stock>()
			.HasIndex(stock => stock.HisseKodu)
			.IsUnique();

		modelBuilder.Entity<WatchlistItem>()
			.HasIndex(item => new { item.KullaniciId, item.HisseId })
			.IsUnique();

		modelBuilder.Entity<User>().Property(user => user.SanalBakiye).HasPrecision(18, 2);

		modelBuilder.Entity<Stock>().Property(stock => stock.GuncelFiyat).HasPrecision(18, 2);
		modelBuilder.Entity<Stock>().Property(stock => stock.HaftalikDegisimOrani).HasPrecision(5, 2);
		modelBuilder.Entity<Stock>().Property(stock => stock.IslemHacmi).HasPrecision(18, 2);

		modelBuilder.Entity<PortfolioItem>().Property(item => item.OrtalamaAlisFiyati).HasPrecision(18, 2);

		modelBuilder.Entity<Transaction>().Property(transaction => transaction.IslemFiyati).HasPrecision(18, 2);
		modelBuilder.Entity<Transaction>().Property(transaction => transaction.ToplamTutar).HasPrecision(18, 2);
	}
}