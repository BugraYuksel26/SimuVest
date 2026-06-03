using Microsoft.EntityFrameworkCore;
using SimuVest.Models;

namespace SimuVest.Data;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new AppDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>());

        context.Database.Migrate();

        var primaryUser = context.Users.FirstOrDefault(user => user.Email == "bugra@simuvest.local");
        if (primaryUser is null)
        {
            primaryUser = new User
            {
                AdSoyad = "Buğra Yüksel",
                Email = "bugra@simuvest.local",
                Rol = "Kullanici",
                OlusturmaTarihi = DateTime.UtcNow.AddDays(-12)
            };
            context.Users.Add(primaryUser);
        }

        primaryUser.AdSoyad = "Buğra Yüksel";
        primaryUser.SifreHash = "123456";
        primaryUser.Rol = "Kullanici";
        primaryUser.SanalBakiye = 125000m;
        primaryUser.AktifMi = true;

        var adminUser = context.Users.FirstOrDefault(user => user.Email == "admin@simuvest.local");
        if (adminUser is null)
        {
            adminUser = new User
            {
                AdSoyad = "SimuVest Admin",
                Email = "admin@simuvest.local",
                Rol = "Yonetici",
                OlusturmaTarihi = DateTime.UtcNow.AddDays(-30)
            };
            context.Users.Add(adminUser);
        }

        adminUser.AdSoyad = "SimuVest Admin";
        adminUser.SifreHash = "123456";
        adminUser.Rol = "Yonetici";
        adminUser.SanalBakiye = 0m;
        adminUser.AktifMi = true;

        context.SaveChanges();

        var bist50Stocks = GetBist50Stocks();
        var bist50Codes = new HashSet<string>(bist50Stocks.Select(stock => stock.HisseKodu), StringComparer.OrdinalIgnoreCase);
        var existingStocks = context.Stocks.ToList();

        foreach (var stock in existingStocks)
        {
            stock.AktifMi = bist50Codes.Contains(stock.HisseKodu);
        }

        foreach (var seededStock in bist50Stocks)
        {
            var existing = existingStocks.FirstOrDefault(stock =>
                string.Equals(stock.HisseKodu, seededStock.HisseKodu, StringComparison.OrdinalIgnoreCase));

            if (existing is null)
            {
                context.Stocks.Add(seededStock);
                continue;
            }

            existing.HisseAdi = seededStock.HisseAdi;
            existing.GuncelFiyat = seededStock.GuncelFiyat;
            existing.HaftalikDegisimOrani = seededStock.HaftalikDegisimOrani;
            existing.IslemHacmi = seededStock.IslemHacmi;
            existing.Aciklama = seededStock.Aciklama;
            existing.AktifMi = true;
        }

        SeedSampleActivity(context, primaryUser.KullaniciId);
        context.SaveChanges();
    }

    private static void SeedSampleActivity(AppDbContext context, int userId)
    {
        var stockMap = context.Stocks
            .Where(stock => stock.AktifMi)
            .ToDictionary(stock => stock.HisseKodu, stock => stock, StringComparer.OrdinalIgnoreCase);

        if (!context.PortfolioItems.Any(item => item.KullaniciId == userId))
        {
            AddPortfolioItem(context, userId, stockMap, "THYAO", 120, 318.40m, 8);
            AddPortfolioItem(context, userId, stockMap, "BIMAS", 32, 498.70m, 6);
            AddPortfolioItem(context, userId, stockMap, "ASELS", 210, 104.20m, 4);
        }

        if (!context.Transactions.Any(item => item.KullaniciId == userId))
        {
            AddTransaction(context, userId, stockMap, "THYAO", "Alis", 80, 301.15m, 12);
            AddTransaction(context, userId, stockMap, "THYAO", "Alis", 40, 352.90m, 8);
            AddTransaction(context, userId, stockMap, "BIMAS", "Alis", 32, 498.70m, 6);
            AddTransaction(context, userId, stockMap, "ASELS", "Alis", 210, 104.20m, 4);
        }

        if (!context.WatchlistItems.Any(item => item.KullaniciId == userId))
        {
            AddWatchlistItem(context, userId, stockMap, "AKBNK", 5);
            AddWatchlistItem(context, userId, stockMap, "TCELL", 3);
            AddWatchlistItem(context, userId, stockMap, "TUPRS", 2);
        }

        if (!context.ContactMessages.Any())
        {
            context.ContactMessages.Add(new ContactMessage
            {
                AdSoyad = "Melis Kaya",
                Email = "melis@example.com",
                Konu = "Portfoy ekrani",
                Mesaj = "Portfoyde gun sonu ozeti de gorunurse daha rahat takip ederim.",
                GonderimTarihi = DateTime.UtcNow.AddDays(-1),
                OkunduMu = false
            });
        }
    }

    private static void AddPortfolioItem(AppDbContext context, int userId, IReadOnlyDictionary<string, Stock> stockMap, string code, int quantity, decimal averagePrice, int daysAgo)
    {
        if (!stockMap.TryGetValue(code, out var stock))
        {
            return;
        }

        context.PortfolioItems.Add(new PortfolioItem
        {
            KullaniciId = userId,
            HisseId = stock.HisseId,
            Adet = quantity,
            OrtalamaAlisFiyati = averagePrice,
            SonGuncellemeTarihi = DateTime.UtcNow.AddDays(-daysAgo)
        });
    }

    private static void AddTransaction(AppDbContext context, int userId, IReadOnlyDictionary<string, Stock> stockMap, string code, string type, int quantity, decimal price, int daysAgo)
    {
        if (!stockMap.TryGetValue(code, out var stock))
        {
            return;
        }

        context.Transactions.Add(new Transaction
        {
            KullaniciId = userId,
            HisseId = stock.HisseId,
            IslemTuru = type,
            Adet = quantity,
            IslemFiyati = price,
            ToplamTutar = quantity * price,
            IslemTarihi = DateTime.UtcNow.AddDays(-daysAgo)
        });
    }

    private static void AddWatchlistItem(AppDbContext context, int userId, IReadOnlyDictionary<string, Stock> stockMap, string code, int daysAgo)
    {
        if (!stockMap.TryGetValue(code, out var stock))
        {
            return;
        }

        context.WatchlistItems.Add(new WatchlistItem
        {
            KullaniciId = userId,
            HisseId = stock.HisseId,
            EklenmeTarihi = DateTime.UtcNow.AddDays(-daysAgo)
        });
    }

    private static List<Stock> GetBist50Stocks()
    {
        return
        [
            new Stock { HisseKodu = "AKBNK", HisseAdi = "Akbank", GuncelFiyat = 71.85m, HaftalikDegisimOrani = -0.84m, IslemHacmi = 3260000000m, Aciklama = "Bankacilik", AktifMi = true },
            new Stock { HisseKodu = "ALARK", HisseAdi = "Alarko Holding", GuncelFiyat = 96.40m, HaftalikDegisimOrani = 1.12m, IslemHacmi = 684000000m, Aciklama = "Holding ve sanayi", AktifMi = true },
            new Stock { HisseKodu = "AEFES", HisseAdi = "Anadolu Efes", GuncelFiyat = 221.30m, HaftalikDegisimOrani = 0.76m, IslemHacmi = 953000000m, Aciklama = "Icecek uretimi", AktifMi = true },
            new Stock { HisseKodu = "ARCLK", HisseAdi = "Arcelik", GuncelFiyat = 172.80m, HaftalikDegisimOrani = -1.05m, IslemHacmi = 711000000m, Aciklama = "Dayanikli tuketim", AktifMi = true },
            new Stock { HisseKodu = "ASELS", HisseAdi = "Aselsan", GuncelFiyat = 118.40m, HaftalikDegisimOrani = 2.88m, IslemHacmi = 3620000000m, Aciklama = "Savunma ve teknoloji", AktifMi = true },
            new Stock { HisseKodu = "ASTOR", HisseAdi = "Astor Enerji", GuncelFiyat = 101.45m, HaftalikDegisimOrani = 1.42m, IslemHacmi = 902000000m, Aciklama = "Enerji ekipmanlari", AktifMi = true },
            new Stock { HisseKodu = "BTCIM", HisseAdi = "Baticim Cimento", GuncelFiyat = 148.60m, HaftalikDegisimOrani = 0.68m, IslemHacmi = 295000000m, Aciklama = "Cimento ve yapi malzemeleri", AktifMi = true },
            new Stock { HisseKodu = "BIMAS", HisseAdi = "BIM Magazalar", GuncelFiyat = 534.50m, HaftalikDegisimOrani = 3.76m, IslemHacmi = 2130000000m, Aciklama = "Perakende", AktifMi = true },
            new Stock { HisseKodu = "BRSAN", HisseAdi = "Borusan Boru", GuncelFiyat = 486.20m, HaftalikDegisimOrani = -0.57m, IslemHacmi = 418000000m, Aciklama = "Sanayi ve boru", AktifMi = true },
            new Stock { HisseKodu = "CCOLA", HisseAdi = "Coca-Cola Icecek", GuncelFiyat = 74.30m, HaftalikDegisimOrani = 2.24m, IslemHacmi = 884000000m, Aciklama = "Icecek uretimi", AktifMi = true },
            new Stock { HisseKodu = "CANTE", HisseAdi = "Can2 Termik", GuncelFiyat = 18.65m, HaftalikDegisimOrani = -1.12m, IslemHacmi = 406000000m, Aciklama = "Enerji uretimi", AktifMi = true },
            new Stock { HisseKodu = "CIMSA", HisseAdi = "Cimsa", GuncelFiyat = 41.95m, HaftalikDegisimOrani = 0.95m, IslemHacmi = 359000000m, Aciklama = "Cimento", AktifMi = true },
            new Stock { HisseKodu = "DSTKF", HisseAdi = "Destek Finans", GuncelFiyat = 73.20m, HaftalikDegisimOrani = 1.34m, IslemHacmi = 164000000m, Aciklama = "Finansman ve faktorin", AktifMi = true },
            new Stock { HisseKodu = "DOAS", HisseAdi = "Dogus Otomotiv", GuncelFiyat = 219.10m, HaftalikDegisimOrani = -0.91m, IslemHacmi = 612000000m, Aciklama = "Otomotiv dagitimi", AktifMi = true },
            new Stock { HisseKodu = "EKGYO", HisseAdi = "Emlak Konut GYO", GuncelFiyat = 13.94m, HaftalikDegisimOrani = 1.88m, IslemHacmi = 1480000000m, Aciklama = "Gayrimenkul gelistirme", AktifMi = true },
            new Stock { HisseKodu = "ENERY", HisseAdi = "Enerya Enerji", GuncelFiyat = 258.40m, HaftalikDegisimOrani = 0.48m, IslemHacmi = 182000000m, Aciklama = "Enerji dagitimi", AktifMi = true },
            new Stock { HisseKodu = "ENKAI", HisseAdi = "Enka Insaat", GuncelFiyat = 71.30m, HaftalikDegisimOrani = 0.73m, IslemHacmi = 655000000m, Aciklama = "Taahhut ve altyapi", AktifMi = true },
            new Stock { HisseKodu = "EREGL", HisseAdi = "Eregli Demir Celik", GuncelFiyat = 51.20m, HaftalikDegisimOrani = 2.11m, IslemHacmi = 1980000000m, Aciklama = "Demir celik uretimi", AktifMi = true },
            new Stock { HisseKodu = "FROTO", HisseAdi = "Ford Otosan", GuncelFiyat = 1138.00m, HaftalikDegisimOrani = 1.67m, IslemHacmi = 1230000000m, Aciklama = "Otomotiv uretimi", AktifMi = true },
            new Stock { HisseKodu = "GUBRF", HisseAdi = "Gubre Fabrikalari", GuncelFiyat = 154.70m, HaftalikDegisimOrani = -1.24m, IslemHacmi = 874000000m, Aciklama = "Kimya ve gubre", AktifMi = true },
            new Stock { HisseKodu = "SAHOL", HisseAdi = "Sabanci Holding", GuncelFiyat = 98.85m, HaftalikDegisimOrani = 1.04m, IslemHacmi = 1490000000m, Aciklama = "Holding", AktifMi = true },
            new Stock { HisseKodu = "KRDMD", HisseAdi = "Kardemir D", GuncelFiyat = 31.45m, HaftalikDegisimOrani = 2.02m, IslemHacmi = 986000000m, Aciklama = "Demir celik", AktifMi = true },
            new Stock { HisseKodu = "KCHOL", HisseAdi = "Koc Holding", GuncelFiyat = 228.90m, HaftalikDegisimOrani = -1.34m, IslemHacmi = 1740000000m, Aciklama = "Holding ve cesitli sektor yatirimlari", AktifMi = true },
            new Stock { HisseKodu = "KONTR", HisseAdi = "Kontrolmatik", GuncelFiyat = 49.60m, HaftalikDegisimOrani = 1.21m, IslemHacmi = 721000000m, Aciklama = "Enerji teknolojileri", AktifMi = true },
            new Stock { HisseKodu = "KUYAS", HisseAdi = "Kuyas Yatirim", GuncelFiyat = 63.70m, HaftalikDegisimOrani = 0.37m, IslemHacmi = 113000000m, Aciklama = "Yatirim", AktifMi = true },
            new Stock { HisseKodu = "MAVI", HisseAdi = "Mavi Giyim", GuncelFiyat = 82.55m, HaftalikDegisimOrani = 1.93m, IslemHacmi = 356000000m, Aciklama = "Perakende giyim", AktifMi = true },
            new Stock { HisseKodu = "MIATK", HisseAdi = "Mia Teknoloji", GuncelFiyat = 63.95m, HaftalikDegisimOrani = -0.44m, IslemHacmi = 447000000m, Aciklama = "Yazilim ve teknoloji", AktifMi = true },
            new Stock { HisseKodu = "MGROS", HisseAdi = "Migros", GuncelFiyat = 561.00m, HaftalikDegisimOrani = 1.58m, IslemHacmi = 1060000000m, Aciklama = "Perakende", AktifMi = true },
            new Stock { HisseKodu = "OYAKC", HisseAdi = "Oyak Cimento", GuncelFiyat = 31.80m, HaftalikDegisimOrani = 0.92m, IslemHacmi = 578000000m, Aciklama = "Cimento", AktifMi = true },
            new Stock { HisseKodu = "PASEU", HisseAdi = "Pasifik Eurasia", GuncelFiyat = 34.50m, HaftalikDegisimOrani = 1.74m, IslemHacmi = 241000000m, Aciklama = "Lojistik", AktifMi = true },
            new Stock { HisseKodu = "PGSUS", HisseAdi = "Pegasus", GuncelFiyat = 236.20m, HaftalikDegisimOrani = 2.28m, IslemHacmi = 1320000000m, Aciklama = "Hava ulasimi", AktifMi = true },
            new Stock { HisseKodu = "PETKM", HisseAdi = "Petkim", GuncelFiyat = 22.84m, HaftalikDegisimOrani = -0.31m, IslemHacmi = 968000000m, Aciklama = "Petrokimya", AktifMi = true },
            new Stock { HisseKodu = "SASA", HisseAdi = "Sasa Polyester", GuncelFiyat = 42.80m, HaftalikDegisimOrani = 0.88m, IslemHacmi = 2430000000m, Aciklama = "Petrokimya ve polyester", AktifMi = true },
            new Stock { HisseKodu = "TAVHL", HisseAdi = "TAV Havalimanlari", GuncelFiyat = 258.90m, HaftalikDegisimOrani = 1.27m, IslemHacmi = 692000000m, Aciklama = "Havalimani isletmeciligi", AktifMi = true },
            new Stock { HisseKodu = "TOASO", HisseAdi = "Tofas", GuncelFiyat = 287.25m, HaftalikDegisimOrani = 1.11m, IslemHacmi = 734000000m, Aciklama = "Otomotiv", AktifMi = true },
            new Stock { HisseKodu = "TRMET", HisseAdi = "TR Anadolu Metal", GuncelFiyat = 31.15m, HaftalikDegisimOrani = -1.18m, IslemHacmi = 214000000m, Aciklama = "Metal ve madencilik", AktifMi = true },
            new Stock { HisseKodu = "TCELL", HisseAdi = "Turkcell", GuncelFiyat = 96.65m, HaftalikDegisimOrani = 0.94m, IslemHacmi = 1760000000m, Aciklama = "Telekomunikasyon", AktifMi = true },
            new Stock { HisseKodu = "TUPRS", HisseAdi = "Tupras", GuncelFiyat = 167.20m, HaftalikDegisimOrani = 1.12m, IslemHacmi = 2910000000m, Aciklama = "Enerji ve rafineri", AktifMi = true },
            new Stock { HisseKodu = "TRALT", HisseAdi = "Turkiye Altin Isletmeleri", GuncelFiyat = 147.55m, HaftalikDegisimOrani = 3.22m, IslemHacmi = 519000000m, Aciklama = "Altin madenciligi", AktifMi = true },
            new Stock { HisseKodu = "THYAO", HisseAdi = "Turk Hava Yollari", GuncelFiyat = 332.75m, HaftalikDegisimOrani = 4.15m, IslemHacmi = 4850000000m, Aciklama = "Havacilik ve ulasim", AktifMi = true },
            new Stock { HisseKodu = "GARAN", HisseAdi = "Garanti BBVA", GuncelFiyat = 121.60m, HaftalikDegisimOrani = -0.38m, IslemHacmi = 3180000000m, Aciklama = "Bankacilik", AktifMi = true },
            new Stock { HisseKodu = "HALKB", HisseAdi = "Halkbank", GuncelFiyat = 19.35m, HaftalikDegisimOrani = 0.42m, IslemHacmi = 1640000000m, Aciklama = "Bankacilik", AktifMi = true },
            new Stock { HisseKodu = "ISCTR", HisseAdi = "Is Bankasi C", GuncelFiyat = 16.48m, HaftalikDegisimOrani = 0.61m, IslemHacmi = 2850000000m, Aciklama = "Bankacilik", AktifMi = true },
            new Stock { HisseKodu = "TSKB", HisseAdi = "TSKB", GuncelFiyat = 12.65m, HaftalikDegisimOrani = 1.08m, IslemHacmi = 754000000m, Aciklama = "Kalkinma bankaciligi", AktifMi = true },
            new Stock { HisseKodu = "TURSG", HisseAdi = "Turkiye Sigorta", GuncelFiyat = 15.28m, HaftalikDegisimOrani = 0.83m, IslemHacmi = 690000000m, Aciklama = "Sigorta", AktifMi = true },
            new Stock { HisseKodu = "SISE", HisseAdi = "Sise Cam", GuncelFiyat = 46.72m, HaftalikDegisimOrani = 0.95m, IslemHacmi = 1540000000m, Aciklama = "Sanayi ve cam urunleri", AktifMi = true },
            new Stock { HisseKodu = "VAKBN", HisseAdi = "Vakifbank", GuncelFiyat = 24.75m, HaftalikDegisimOrani = 0.58m, IslemHacmi = 1410000000m, Aciklama = "Bankacilik", AktifMi = true },
            new Stock { HisseKodu = "TTKOM", HisseAdi = "Turk Telekom", GuncelFiyat = 54.60m, HaftalikDegisimOrani = 1.49m, IslemHacmi = 873000000m, Aciklama = "Telekomunikasyon", AktifMi = true },
            new Stock { HisseKodu = "ULKER", HisseAdi = "Ulker", GuncelFiyat = 139.40m, HaftalikDegisimOrani = 1.17m, IslemHacmi = 498000000m, Aciklama = "Gida", AktifMi = true },
            new Stock { HisseKodu = "YKBNK", HisseAdi = "Yapi Kredi", GuncelFiyat = 34.22m, HaftalikDegisimOrani = -0.26m, IslemHacmi = 2740000000m, Aciklama = "Bankacilik", AktifMi = true }
        ];
    }
}