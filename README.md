# SimuVest

SimuVest, BIST 50 hisseleri icin canli piyasa takibi, portfoy yonetimi, izleme listesi ve islem kaydi sunan ASP.NET Core MVC tabanli bir web uygulamasidir.

## Kullanilan Yapi

- ASP.NET Core MVC
- Entity Framework Core
- SQL Server Express
- Razor Views
- Bootstrap ve ozel CSS
- Yahoo Finance uzerinden canli fiyat ve grafik verisi

## Projede Bulunan Moduller

- Ana sayfa ve piyasa ozeti
- Hisseler listesi
- Hisse detay sayfasi
- Alis ve satis islemleri
- Portfoy takibi
- Islem gecmisi
- Izleme listesi
- Kullanici girisi ve kayit
- Profil sayfasi
- Iletisim sayfasi
- Admin paneli

## Calistirma Adimlari

1. Bilgisayarda SQL Server Express kurulu olmali.
2. `appsettings.json` icindeki baglanti cumlesi yerel SQL Server orneginize uygun olmali.
3. Proje klasorunde terminal acip `dotnet restore` komutunu calistirin.
4. Ardindan `dotnet run` komutunu calistirin.
5. Uygulama varsayilan olarak `http://localhost:5152` adresinde acilir.

## Veritabani Bilgisi

- Baglanti cumlesi: `Server=localhost\\SQLEXPRESS;Database=SimuVestDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`
- Uygulama acilisinda seed veriler otomatik kontrol edilir.
- Kayitli kullanici, portfoy, islem, izleme listesi ve iletisim verileri SQL Server uzerinde tutulur.

## Canli Veri Kaynagi

- Hisse fiyatlari ve grafik verileri Yahoo Finance servisinden cekilir.
- Kayitli uygulama verileri ile canli piyasa verisi birbirinden ayridir.

## Giris Bilgisi

- Giris ekrani uzerindeki hizli hesap kartlari kullanilabilir.
- Admin paneli icin seed edilen yonetici hesabi uygulama icinde hazirdir.

## Klasor Yapisi Ozeti

- `Controllers/`: Sayfa akislarini yoneten controller dosyalari
- `Data/`: Veritabani baglami, seed veriler ve kataloglar
- `Models/`: Veri modelleri
- `Services/`: Canli veri servisleri
- `ViewModels/`: Ekran veri modelleri
- `Views/`: Razor sayfalari
- `wwwroot/`: CSS, JavaScript ve statik dosyalar
- `Migrations/`: Veritabani migration dosyalari

## Tekrar Edilebilirlik Notu

Projeyi baska bir bilgisayarda calistirmak icin SQL Server Express baglantisinin hazir olmasi gerekir. Uygulama tarafi proje klasoru icindedir, ancak veritabani fiziksel olarak SQL Server tarafinda tutulur.