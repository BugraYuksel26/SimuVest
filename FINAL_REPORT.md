# SimuVest Final Report

## Proje Ozeti

SimuVest, BIST 50 hisseleri icin canli piyasa verisi takibi, portfoy yonetimi, alim-satim islemleri, izleme listesi ve kullanici yonetimi sunan bir web uygulamasidir. Proje, kullanicinin piyasa hareketlerini izleyebilmesi ve sanal portfoy uzerinden temel yatirim akislarini deneyimleyebilmesi amaciyla gelistirilmistir.

## Kullanilan Teknolojiler

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server Express
- Razor View Engine
- Bootstrap
- Chart.js
- Yahoo Finance veri servisi

## Sistem Modulleri

Projede su moduller yer almaktadir:

1. Ana sayfa ve piyasa ozet ekrani
2. Hisseler listeleme ekrani
3. Hisse detay, grafik ve yorum ekrani
4. Kullanici kayit ve giris akisi
5. Portfoy yonetimi
6. Alim-satim islem gecmisi
7. Izleme listesi
8. Iletisim modulu
9. Profil guncelleme modulu
10. Admin paneli

## Veritabani Yapisi

Uygulamada SQL Server tabanli bir veritabani kullanilmaktadir. Temel tablolar su sekildedir:

- Users
- Stocks
- PortfolioItems
- Transactions
- WatchlistItems
- ContactMessages

Kayitli kullanici bilgileri, portfoy hareketleri, islem gecmisi ve iletisim kayitlari veritabaninda tutulmaktadir.

## Canli Veri Kullanimi

Uygulamada hisse fiyatlari ve grafik verileri Yahoo Finance servisi uzerinden alinmaktadir. Boylece liste ve detay sayfalarinda dinamik piyasa verisi gosterilmektedir.

## Uygulama Akisi

Kullanici sisteme giris yaptiktan sonra ana panel, hisse listesi, detay sayfalari, portfoy ve izleme listesi ekranlari uzerinden uygulamayi kullanabilir. Hisse detay sayfasinda secilen hisseye ait grafik, fiyat degisimi ve uzun vade yorumlari gorulebilir. Alim-satim islemleri sonrasinda portfoy ve islem gecmisi otomatik guncellenir.

## Tasarim Yaklasimi

Arayuzde koyu tonlar kullanilarak finans uygulamasi hissi veren temiz ve okunabilir bir yapi tercih edilmistir. Ana sayfa, hisse listesi ve detay ekranlari ayni tasarim dili ile olusturulmustur. Masaustu ve mobil kullanimda okunabilirlik korunmaya calisilmistir.

## Test ve Dogrulama

Proje icin temel derleme ve sayfa akis kontrolleri yapilmistir. Uygulama `dotnet build` ile basarili sekilde derlenmektedir. Giris, hisse detay, portfoy, islemler, izleme listesi, iletisim ve admin sayfalari uzerinde temel akis dogrulanmistir.

## Sonuc

SimuVest, istenen temel finans uygulamasi modullerini bir araya getiren calisabilir bir web projesidir. Canli veri kullanimi, veritabani destegi ve moduler sayfa yapisi ile teslime uygun hale getirilmistir.