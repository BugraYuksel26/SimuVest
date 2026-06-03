using SimuVest.Models;
using SimuVest.ViewModels;

namespace SimuVest.Data;

public static class KapSummaryCatalog
{
    private static readonly IReadOnlyDictionary<string, KapCompanyNote> Notes = new Dictionary<string, KapCompanyNote>(StringComparer.OrdinalIgnoreCase)
    {
        ["AEFES"] = new("Talep korunuyor, marj takibi onemli", "Ic pazar ve ihracat dengesi buyumeyi tasiyor ancak maliyet geciskenligi karlilikta dalgalanma yaratabilir.", "Hacim buyumesi var ama tempo normalize olabilir", "Marj kalitesi dikkatle izlenmeli", "Finansman baskisi sinirli fakat kur etkisi takip edilmeli", "Net kar ile nakit akisi ayni yondeyse karar guclenir"),
        ["AKBNK"] = new("Kredi buyumesi kontrollu, verimlilik avantajli", "Komisyon gelirleri ve operasyonel verimlilik destekleyici olsa da faiz marji baskisi yakindan izlenmeli.", "Kredi hacmi buyuyor ama secici olmasi olumlu", "Karlilik verimlilikle destekleniyor", "Fonlama maliyeti ve tahsilat kalitesi izlenmeli", "Marj ve aktif kalite birlikte teyit edilirse daha saglikli"),
        ["ALARK"] = new("Karma yapi firsat da risk de uretiyor", "Holding yapisi nedeniyle farkli is kollarinin katkisi buyumeyi destekleyebilir ancak dalgali gelir kompozisyonu dikkat ister.", "Cesitli is kollarindan gelen buyume var", "Karlilik proje zamanlamasina duyarli", "Borcluluk tek kalemde degil parcalarda izlenmeli", "Yeni proje akisi ve nakit donus hizina bak"),
        ["ARCLK"] = new("Ic talep zayiflasa da marka gucu korunuyor", "Beyaz esya tarafinda fiyatlama gucu destek verse de ic talep ve ihracat temposu birlikte izlenmeli.", "Buyume var ama tuketici talebine duyarli", "Marj yapisi maliyet yonetimine bagli", "Kur ve finansman giderleri baski yaratabilir", "Stok devir hizi ve ihracat katkisi teyit edilmeli"),
        ["ASELS"] = new("Siparis havuzu guclu, teslim ritmi belirleyici", "Savunma tarafindaki siparis birikimi hikayeyi destekliyor ancak teslimat takvimi karlilik zamanlamasini degistirebilir.", "Siparis bazli buyume suruyor", "Karlilik proje teslimine bagli olarak guclenebilir", "Borcluluk baskisi dusuk olsa da tahsilat dongusu izlenmeli", "Bakiye siparis ve tahsilat kalitesi birlikte okunmali"),
        ["ASTOR"] = new("Enerji yatirimlari destekleyici ama tempo sorgulanmali", "Siparis akisi guclu gorunse de hizli buyume donemlerinde kapasite ve marj disiplinini kontrol etmek gerekir.", "Buyume yuksek fakat surdurulebilirligi sorgulanmali", "Karlilik buyumeyle birlikte korunmali", "Isletme sermayesi baskisi olusabilir", "Yeni siparis ile tahsilat dengesini beraber izle"),
        ["BTCIM"] = new("Cimento talebi destekliyor ama maliyet hassas", "Bolgesel talep olumlu olsa da enerji giderleri ve fiyatlama gucu kar marjini belirler.", "Buyume orta tempoda", "Karlilik enerji maliyetine duyarli", "Borcluluk yonetilebilir ama yatirim donemi izlenmeli", "Tonaj ve marj ayni anda iyilesiyorsa daha olumlu"),
        ["BIMAS"] = new("Defansif buyume yapisi korunuyor", "Magaza verimliligi ve fiyatlama gucu sayesinde buyume surse de marj tarafinda asiri bozulma olmamasi gerekir.", "Satis buyumesi suruyor", "Karlilik savunmaci yapida kalabilir", "Borcluluk baskisi gorece sinirli", "Ayni magazalarda buyume ile net kar uyumuna bak"),
        ["BRSAN"] = new("Sanayi dongusu desteklerse ivme devam eder", "Siparis kalitesi ve ihracat temposu olumluysa buyume korunabilir ancak sanayi dongusundeki soguma riski yuksek.", "Buyume dis talebe bagli", "Marjlar siparis karmasina duyarli", "Borcluluk yatirim donemlerinde artabilir", "Ihracat kalemi ve faaliyet kari birlikte okunmali"),
        ["CCOLA"] = new("Yaygin dagitim agirligi avantaja donusuyor", "Uluslararasi operasyonlar buyumeyi beslese de kur, enerji ve hammadde maliyeti kararlari etkileyebilir.", "Ciro buyumesi dagitimla destekleniyor", "Karlilik maliyet geciskenligiyle sinanir", "Net borc seviyesi ve kur etkisi izlenmeli", "Serbest nakit akisi gucluyse hikaye daha saglam"),
        ["CANTE"] = new("Gelir akisi guclu olsa da kalite sorgulanmali", "Enerji uretim gelirleri destekleyici gorunse de fiyat oynakligi ve finansman giderleri tabloyu zorlayabilir.", "Buyume donemsel olabilir", "Karlilik enerji fiyatlarina asiri duyarli", "Borcluluk ve finansman gideri ana risk", "Faaliyet karliligi ile net karin ayri ayri bakilmasi gerekir"),
        ["CIMSA"] = new("Dis pazar katkisi pozitif ama maliyet baskisi var", "Yapi malzemeleri tarafinda ihracat ve niche urunler destek verse de marj tarafini enerji ve lojistik maliyeti belirler.", "Buyume nispeten dengeli", "Karlilik urun karmasi gucluyse desteklenir", "Borcluluk yonetilebilir fakat CAPEX izlenmeli", "Yuksek katma degerli urun payini kontrol et"),
        ["DSTKF"] = new("Finansman hacmi buyuyor ama risk maliyeti kritik", "Hacim buyumesi olumlu gorunse de fonlama maliyeti ve tahsilat kalitesi dengesi bozulmamali.", "Buyume kredi genislemesiyle geliyor", "Karlilik spread kalitesine bagli", "Borcluluk ve fonlama maliyeti ana gosterge", "Takibe donusum ve ozkaynak gucunu birlikte izle"),
        ["DOAS"] = new("Dagitim gucu var ama talep dongusu zayiflayabilir", "Marka portfoyu destekleyici olsa da otomotiv talebi yavasladiginda marjlar hizla baskilanabilir.", "Buyume talep dongusune bagli", "Karlilik stok yonetimiyle korunur", "Borcluluk operasyonel olarak izlenebilir seviyede", "Stok devir hizi ve kampanya etkisini takip et"),
        ["EKGYO"] = new("Proje teslimleri buyumeyi tasiyor", "Gayrimenkul projelerinde teslimat takvimi ve tahsilat hizi olumluysa hikaye korunur, aksi halde gelir oynakligi artar.", "Buyume proje teslimine bagli", "Karlilik teslim zamaniyla dalgalanir", "Borcluluk ve arsa finansmani dikkat ister", "Pesinat/tahsilat dengesi gucluyse daha olumlu"),
        ["ENERY"] = new("Dagitim tarafinda olcek buyuyor", "Regule gelir yapisi destekleyici olsa da yatirim donemlerinde finansman baskisi artabilir.", "Buyume yatirimla destekleniyor", "Karlilik regule yapi sayesinde dengeli olabilir", "Net borc ve finansman gideri yakindan izlenmeli", "Yatirim harcamasi ile nakit uretimi ayni anda okunmali"),
        ["ENKAI"] = new("Nakit gucu ve proje portfoyu destekleyici", "Taahhut ve enerji karmasi uzun vadeli denge sunuyor ancak yeni proje akisi hiz keserse momentum yavaslayabilir.", "Buyume proje birikimiyle destekleniyor", "Karlilik gorece istikrarli", "Borcluluk baskisi sinirli", "Yeni is alimi ile nakit pozisyonunu birlikte yorumla"),
        ["EREGL"] = new("Celik dongusu belirleyici olmaya devam ediyor", "Fiyatlama gucu ve global celik dongusu destekliyse toparlanma gelir fakat marjlar emtia fiyatlariyla hizla bozulabilir.", "Buyume emtia dongusune bagli", "Karlilik spread kalitesine hassas", "Borcluluk yonetilebilir fakat kar dalgali olabilir", "FAVOK marji ile net nakit pozisyonunu ayni anda oku"),
        ["FROTO"] = new("Siparis ve ihracat dengesi guclu", "Uretim ve ihracat kapasitesi destekleyici olsa da model karmasi ve Avrupa talebi hikayenin omurgasini olusturuyor.", "Buyume siparis ve ihracatla tasiniyor", "Karlilik yuksek katma degerli urunle guclenir", "Borcluluk yatirim donemlerinde izlenmeli", "Yatirim kapasitesi ile nakit yaratma uyumlu olmali"),
        ["GUBRF"] = new("Tarim temasi destekliyor ama oynaklik yuksek", "Urun fiyatlari ve operasyonel kalemler buyumeyi destekleyebilir ancak kar kalitesinde istikrar her zaman kolay degil.", "Buyume donemsel olarak guclu olabilir", "Karlilik dalgali ve haber akisina duyarli", "Borcluluk ile finansman gideri yakindan izlenmeli", "Tek seferlik etkiler ayiklanarak kar okunmali"),
        ["SAHOL"] = new("Holding iskonto ve cesitlilik avantaj sunuyor", "Banka, enerji ve sanayi karmasi buyumeyi dagitiyor ancak grup genelinde borc ve nakit akisinin dengesi ana konu.", "Buyume grup sirketlerine yayiliyor", "Karlilik cesitlilikle destekleniyor", "Borcluluk konsolide okunmali", "NAD iskonto ile operasyonel nakit akisina birlikte bak"),
        ["KRDMD"] = new("Urun karmasi iyilesirse tablo toparlanir", "Celik tarafinda talep ve fiyatlama destekliyse marjlar toparlanabilir fakat emtia dongusu riski hala belirgin.", "Buyume sektorel donguye bagli", "Karlilik spread ve enerji maliyetiyle sekillenir", "Borcluluk yonetilebilir ama kar hassas", "Tonaj artisinin marja yansiyip yansimadigini kontrol et"),
        ["KCHOL"] = new("Cesitlendirilmis yapi savunma sagliyor", "Farkli sektorlerin katkisi uzun vadede denge saglasa da her bir ana istirakin performansi toplami belirliyor.", "Buyume tek kaleme bagli degil", "Karlilik grup karmasiyla dengeleniyor", "Borcluluk holding seviyesinde dikkatle okunmali", "NAD iskontosu ve temettu kapasitesini beraber yorumla"),
        ["KONTR"] = new("Buyume guclu ama kalite teyidi gerekli", "Yeni enerji ve teknoloji projeleri hikayeyi tasisa da hizli buyume donemlerinde tahsilat ve nakit disiplini kritik hale gelir.", "Buyume hizli fakat teyit gerektiriyor", "Karlilik proje teslimine bagli dalgalanabilir", "Borcluluk ve isletme sermayesi baskisi olusabilir", "Tahsilat temposu ve backlog kalitesi birlikte incelenmeli"),
        ["KUYAS"] = new("Yatirim temasi potansiyel sunuyor ama gorunurluk sinirli", "Gelir akisinin kalitesi ve duzenliligi netlesmeden buyume hikayesi kolay kirilgan olabilir.", "Buyume dusuk gorunurlukte", "Karlilik surekliligi teyit istemektedir", "Borcluluk ve kaynak kullanimi dikkat ister", "Operasyonel gelir ile tek seferlik gelir ayiklanmali"),
        ["MAVI"] = new("Marka gucu destekliyor ama talep hassas", "Perakende giyimde stok yonetimi ve fiyatlama disiplini korunursa buyume surer; talep sogumasinda marj baskisi gelebilir.", "Buyume marka gucuyle destekleniyor", "Karlilik stok ve iskonto politikasina bagli", "Borcluluk yonetilebilir seviyede kalmali", "Ayni magaza buyumesi ile marj uyumuna bak"),
        ["MIATK"] = new("Teknoloji hikayesi cazip ama oynak", "Siparis ve proje duyarliligi buyume potansiyeli sunuyor fakat gorunurluk ve tahsilat kalitesi dikkatle okunmali.", "Buyume yuksek ama degisken", "Karlilik proje karmasiyla hizla degisebilir", "Borcluluk simdilik ikincil ama nakit dongusu onemli", "Backlog ve nakit donusu birlikte okunmali"),
        ["MGROS"] = new("Operasyonel olcek buyumeyi destekliyor", "Perakende tarafinda hacim ve online entegrasyon destekleyici olsa da marj korunumu ve borc yonetimi kritik basliklar.", "Buyume cok kanalli yapidan destek aliyor", "Karlilik verimlilikle korunmali", "Borcluluk ve kira benzeri yukumlulukler izlenmeli", "Nakit uretimi ile magaza buyumesi uyumlu olmali"),
        ["OYAKC"] = new("Cimento dengesinde maliyet en kritik kalem", "Ic talep ve ihracat destegi olumlu olsa da enerji fiyatlari ve kapasite kullanimi marjlarin ana belirleyicisi.", "Buyume orta tempoda suruyor", "Karlilik maliyet baskisina acik", "Borcluluk yatirim harcamalariyla izlenmeli", "Tonaj artisi kar marjina yansiyorsa daha olumlu"),
        ["PASEU"] = new("Lojistik hikayesi buyuyor ama operasyonel kalite izlenmeli", "Yeni hatlar ve hacim buyumesi destekleyici olsa da kar kalitesi ve nakit yaratma hizi teyit gerektirir.", "Buyume hat gelisimiyle guclu", "Karlilik olcek buyumesiyle desteklenmeli", "Borcluluk ve finansman gideri dikkat ister", "Nakit akisi ile buyume yatirimi dengelenmeli"),
        ["PGSUS"] = new("Talep guclu, maliyet yonetimi belirleyici", "Yolcu buyumesi ve birim gelir pozitifse hikaye tasinir ancak yakit ve kur maliyeti marji hizla etkileyebilir.", "Buyume yolcu trafiğiyle destekleniyor", "Karlilik birim gelir ve maliyet dengesine bagli", "Borcluluk filoya ve leasinge duyarli", "Doluluk ile birim gelir ayni anda gucluyse daha olumlu"),
        ["PETKM"] = new("Spread zayiflarsa hikaye yorulur", "Petrokimya tarafinda marj ve stok etkileri buyumeden daha fazla belirleyici olabilir.", "Buyume emtia dongusune bagli", "Karlilik spread kalitesine hassas", "Borcluluk yonetilebilir olsa da kar oynak", "Operasyonel kar ile net kar farki dikkatle incelenmeli"),
        ["SASA"] = new("Yatirim hikayesi buyuk ama denge gerekiyor", "Kapasite ve yatirim temasi ilgiyi canli tutsa da borcluluk, finansman gideri ve devreye giris takvimi ayni anda okunmali.", "Buyume yatirimla hizli", "Karlilik devreye giris verimliligine bagli", "Borcluluk artisi ana risk basligi", "Yeni kapasitenin nakit yaratmaya ne zaman donecegini izle"),
        ["TAVHL"] = new("Havalimani operasyonlari destekleyici", "Yolcu artisi ve ticari gelirler destekliyse buyume korunur ancak yeni yatirimlar borc tarafini hassaslastirabilir.", "Buyume yolcu ve ticari gelirle geliyor", "Karlilik operasyonel kaldiracla guclenebilir", "Borcluluk ihale ve yatirimla artabilir", "Yeni hat ve havalimani katkisini ayirarak oku"),
        ["TOASO"] = new("Uretim gucu suruyor ama talep normallesebilir", "Model karmasi ve ihracat akisi destekleyici olsa da ic talep zayifladiginda marj takibi on plana cikar.", "Buyume uretim tarafinda suruyor", "Karlilik model karmasina bagli", "Borcluluk kontrol altinda kalmali", "Ihracat katkisi ile ic pazar temposunu birlikte izle"),
        ["TRMET"] = new("Metal temasi var ama gorunurluk sinirli", "Fiyat hareketi ve operasyonel kalite ayni yonde gitmiyorsa hikaye hizla zayiflayabilir.", "Buyume sinirli gorunurlukte", "Karlilik surekliligi teyit istemektedir", "Borcluluk ve finansman yapisi dikkat ister", "Tek seferlik gelir etkisini ayiklayarak oku"),
        ["TCELL"] = new("Abone ve veri kullanimi destekleyici", "Abone kalitesi ve ARPU artisi buyumeyi tasirken sermaye harcamasi ve net borc dengesi izlenmeli.", "Buyume operasyonel olarak istikrarli", "Karlilik nakit yaratimi ile destekleniyor", "Borcluluk kontrol altinda kalmali", "Serbest nakit akisi ile abone buyumesi birlikte okunmali"),
        ["TUPRS"] = new("Rafineri marji hikayenin cekirdegi", "Urun marjlari ve kapasite kullanimi gucluyse tablo toparlanir; aksi halde kar hizla normallesebilir.", "Buyume emtia ve marj dongusune bagli", "Karlilik rafineri marji ile sekillenir", "Borcluluk yonetilebilir ama kar volatil olabilir", "Stok kari yerine faaliyet kalitesine odaklan"),
        ["TRALT"] = new("Altin temasi destekliyor ama kur ve maliyet hassas", "Altin fiyati ve uretim verimliligi birlikte destekliyorsa hikaye guclenir; aksi halde oynaklik artabilir.", "Buyume emtia destegiyle guclenebilir", "Karlilik altin fiyati ve maliyet dengesine bagli", "Borcluluk sinirli olsa da yatirim giderleri izlenmeli", "Uretim maliyeti ve ons fiyatini birlikte oku"),
        ["THYAO"] = new("Yolcu trafigi ve kargo iki ayri kaldirac sagliyor", "Doluluk, birim gelir ve kargo katkisiyla buyume korunabilir ancak yakit ve kur oynakligi ana risktir.", "Buyume operasyonel hacimle suruyor", "Karlilik birim gelir tarafinda belirleniyor", "Borcluluk filo finansmani nedeniyle hassas", "Yolcu buyumesi marja yansiyorsa hikaye daha guclu"),
        ["GARAN"] = new("Verimlilik ve komisyon agirligi guclu", "Banka tarafinda ucret komisyon gelirleri destekleyici olsa da marj baskisi ve risk maliyeti birlikte okunmali.", "Buyume kontrollu ve dengeli", "Karlilik verimlilikle destekleniyor", "Borcluluk yerine aktif kalite ve fonlama izlenmeli", "Marj baskisi azaliyorsa uzun vade hikayesi guclenir"),
        ["HALKB"] = new("Kamusal yonelim nedeniyle marj hassas", "Kredi politikasi ve tahsilat kalitesi birlikte okunmali; karlilikta duz ve istikrarli bir gorunum her zaman kolay olmayabilir.", "Buyume kredi hacmine dayali", "Karlilik baski altinda kalabilir", "Fonlama maliyeti ve aktif kalite onemli", "Takipteki kredi egilimi yakindan izlenmeli"),
        ["ISCTR"] = new("Genis tabanli banka hikayesi daha dengeli", "Mevduat tabani, ucret gelirleri ve kredi karmasi destekleyici olsa da marj trendi ana belirleyici olmaya devam ediyor.", "Buyume dengeli", "Karlilik cesitlendirilmis gelirle destekleniyor", "Aktif kalite ve fonlama maliyeti izlenmeli", "Sermaye gucu ile risk maliyetini birlikte degerlendir"),
        ["TSKB"] = new("Uzun vadeli kredi yapisi denge sagliyor", "Kalkinma bankasi modelinde kredi kalitesi ve fonlama maliyeti kadar ozkaynak karliligi de belirleyici.", "Buyume secici ve istikrarli", "Karlilik yaygin ama kontrollu", "Fonlama tarafi ana risk basligi", "Sermaye yeterliligi ile ROE birlikte okunmali"),
        ["TURSG"] = new("Prim uretimi guclu fakat hasar dengesi onemli", "Sigorta tarafinda teknik karlilik, prim buyumesi kadar kritik; finansal gelirler tek basina yeterli gorulmemeli.", "Buyume prim uretimiyle geliyor", "Karlilik hasar prim dengesine bagli", "Borcluluk ikincil, rezerv kalitesi daha onemli", "Teknik kar ile yatirim gelirini ayirarak oku"),
        ["SISE"] = new("Olcek gucu var ama enerji maliyeti sinar", "Cam tarafinda ciro ve ihracat destegi olumlu olsa da enerji maliyetleri ve talep zayifligi marji baskilayabilir.", "Buyume urun cesitliligiyle destekleniyor", "Karlilik enerji giderine hassas", "Borcluluk yonetilebilir olsa da yatirimlar izlenmeli", "Faaliyet marji toparlaniyorsa hikaye guclenir"),
        ["VAKBN"] = new("Buyume var ama marj kalitesi takipte", "Kamusal banka yapisinda kredi genislemesi destekleyici olsa da marj, tahsilat ve sermaye yeterliligi birlikte okunmali.", "Buyume kredi tarafinda suruyor", "Karlilik marj baskisina acik", "Fonlama maliyeti ve aktif kalite izlenmeli", "Net faiz marji iyilesmiyorsa temkinli kal"),
        ["TTKOM"] = new("Abone tabani guclu, borcluluk hassas", "Telekom tarafinda operasyonel nakit uretimi destekleyici olsa da yuksek borc ve finansman gideri tabloyu zorlayabilir.", "Buyume abone ve veri talebiyle geliyor", "Karlilik operasyonel olarak destekleniyor", "Borcluluk ve finansal giderler ana risk", "Nakit akisi borc servisinden guclu kalmali"),
        ["ULKER"] = new("Marka gucu olumlu ama borc okumasini ihmal etme", "Gida tarafinda fiyatlama gucu destekleyici olsa da borcluluk seviyesi ve finansman giderleri yakindan takip edilmeli.", "Buyume marka destegiyle suruyor", "Karlilik hammadde ve fiyatlama dengesine bagli", "Borcluluk ve finansal gider artisi ana risk", "Net borc/FAVOK dengesini teyit et"),
        ["YKBNK"] = new("Komisyon destegi var ama marj sorusu suruyor", "Banka tarafinda gelir cesitliligi destekleyici olsa da net faiz marji ve risk maliyeti nihai resmi belirler.", "Buyume dengeli fakat secici", "Karlilik komisyonla destekleniyor", "Aktif kalite ve fonlama maliyeti izlenmeli", "Marj toparlaniyorsa gorunum daha yapici olur")
    };

    public static KapCompanySummary GetForStock(Stock stock, decimal currentPrice)
    {
        if (Notes.TryGetValue(stock.HisseKodu, out var note))
        {
            return CreateSummary(stock, note, currentPrice);
        }

        var fallback = new KapCompanyNote(
            "Operasyonel tablo teyit bekliyor",
            "Son donemde buyume ve karlilik dengesi bir arada okunmali; tek kalemlik iyilesmeler yeterli olmayabilir.",
            "Buyume gorunumu temkinli",
            "Karlilik kalitesi teyit istemektedir",
            "Borcluluk ve finansman gideri birlikte izlenmeli",
            "Nakit akisi ile net kar ayni yonde olmali");

        return CreateSummary(stock, fallback, currentPrice);
    }

    private static KapCompanySummary CreateSummary(Stock stock, KapCompanyNote note, decimal currentPrice)
    {
        var targetReturn = DetermineTargetReturn(note);
        var targetPrice = Math.Round(currentPrice * (1 + (targetReturn / 100m)), 2, MidpointRounding.AwayFromZero);

        return new KapCompanySummary
        {
            Heading = $"KAP ozeti: {note.Heading}",
            Summary = $"{stock.HisseAdi} tarafinda {note.Overview}",
            AnalystComment = BuildAnalystComment(stock, note, targetReturn),
            Recommendation = BuildRecommendation(note, targetReturn),
            TargetPrice = targetPrice,
            TargetReturn = targetReturn,
            Metrics =
            [
                new StockInsightMetricViewModel { Label = "Buyume", Value = note.Growth, Tone = "neutral" },
                new StockInsightMetricViewModel { Label = "Karlilik", Value = note.Profitability, Tone = "positive" },
                new StockInsightMetricViewModel { Label = "Borcluluk", Value = note.Debt, Tone = note.Debt.Contains("risk", StringComparison.OrdinalIgnoreCase) || note.Debt.Contains("artis", StringComparison.OrdinalIgnoreCase) || note.Debt.Contains("baski", StringComparison.OrdinalIgnoreCase) ? "warning" : "neutral" },
                new StockInsightMetricViewModel { Label = "Yonetim Notu", Value = note.Recommendation, Tone = "positive" }
            ],
            Checklist =
            [
                $"Gelir buyumesi ile net kar kalitesi ayni yonde kalmali.",
                note.Growth,
                note.Profitability,
                note.Recommendation,
                note.Debt
            ]
        };
    }

    private static decimal DetermineTargetReturn(KapCompanyNote note)
    {
        var text = $"{note.Heading} {note.Overview} {note.Growth} {note.Profitability} {note.Debt} {note.Recommendation}";
        var positiveScore = CountMatches(text, "guclu", "destek", "korunuyor", "istikrarli", "avantaj", "pozitif", "verimlilik", "savunma", "denge", "yayiliyor", "toparlaniyor");
        var cautionScore = CountMatches(text, "risk", "baski", "zayif", "sorgu", "oynak", "hassas", "artis", "temkin", "normalles", "dalgali", "zorlayabilir");
        var targetReturn = 12m + (positiveScore * 1.2m) - (cautionScore * 0.9m);

        return Math.Clamp(targetReturn, 8m, 22m);
    }

    private static string BuildAnalystComment(Stock stock, KapCompanyNote note, decimal targetReturn)
    {
        return $"{stock.HisseAdi} tarafinda ana hikaye {ToSentenceBody(note.Growth)}. Buna karsi {ToSentenceBody(note.Debt)}. {ToSentenceBody(note.Profitability)} gorunumu korunursa orta vadede hissede %{targetReturn:N0} civari alan acik kalabilir.";
    }

    private static string BuildRecommendation(KapCompanyNote note, decimal targetReturn)
    {
        var debtText = note.Debt.ToLowerInvariant();
        var growthText = note.Growth.ToLowerInvariant();

        if (debtText.Contains("risk") || debtText.Contains("baski") || debtText.Contains("artis"))
        {
            return targetReturn >= 14m
                ? "Orta vadede temkinli pozitif bakis korunabilir; geri cekilmelerde kademeli toplama daha saglikli duruyor."
                : "Orta vadede aceleci olmak yerine bilanconun borc ve marj tarafini yeniden teyit etmek daha saglikli duruyor.";
        }

        if (growthText.Contains("guclu") || growthText.Contains("suruyor") || growthText.Contains("destek"))
        {
            return "Orta vadede ana senaryo pozitif; sert yukselis kovalamak yerine kademeli ekleme daha dogru gorunuyor.";
        }

        return "Orta vadede izleme listesinde tutulabilir; operasyonel teyit geldikce pozisyon artirma senaryosu daha temiz duruyor.";
    }

    private static int CountMatches(string text, params string[] tokens)
    {
        var lowered = text.ToLowerInvariant();
        return tokens.Count(token => lowered.Contains(token, StringComparison.Ordinal));
    }

    private static string ToSentenceBody(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var trimmed = value.Trim().TrimEnd('.');
        return char.ToLowerInvariant(trimmed[0]) + trimmed[1..];
    }
}

public class KapCompanySummary
{
    public string Heading { get; set; } = string.Empty;

    public string Summary { get; set; } = string.Empty;

    public string AnalystComment { get; set; } = string.Empty;

    public string Recommendation { get; set; } = string.Empty;

    public decimal TargetPrice { get; set; }

    public decimal TargetReturn { get; set; }

    public List<StockInsightMetricViewModel> Metrics { get; set; } = [];

    public List<string> Checklist { get; set; } = [];
}

public record KapCompanyNote(
    string Heading,
    string Overview,
    string Growth,
    string Profitability,
    string Debt,
    string Recommendation);