# C# Eğitim Örnekleri

Bu depo, C# öğrenimini desteklemek amacıyla hazırlanmış iki bağımsız .NET konsol örneği içerir. Projeler birbirinden bağımsız çalıştırılır ve yalnızca sentetik örnek değerler kullanır.

## Depo ve proje tarihleri

- **Depo oluşturulma ve ilk herkese açık yayın tarihi:** 2026-12-04.
- **Belge Dönüştürücü proje çalışma/oluşturma tarihi:** 2026-12-03.
- **Video İlerleme Takip proje çalışma/oluşturma tarihi:** 2026-12-04.
- Proje tarihleri, dosya sistemi saatlerine değil, ilgili günlük çalışma kayıtlarında yer alan tarihlere dayanır. İki proje GitHub'da ilk kez 2026-12-04 tarihinde yayımlandı.

## Projeler

### Belge Dönüştürücü

- **Oluşturulma tarihi:** 2026-12-03.
- **Amaç:** Sentetik belge kayıtlarını modele dönüştürmek, temel alanları doğrulamak, JSON serileştirme/geri okuma yapmak ve asenkron işlem akışını göstermek.
- **Örnek akış:** İki sahte kayıt oluşturulur; geçerli kayıt simüle edilmiş asenkron işleme alınır, sıfır sayfalı kayıt doğrulama hatasıyla reddedilir.
- [Ayrıntılı proje README'si](BelgeDonusturucu/README.md)

### Video İlerleme Takip

- **Oluşturulma tarihi:** 2026-12-04.
- **Amaç:** Video süreleri ve izlenmiş dakikalardan kalan süreyi ve tamamlanma yüzdesini hesaplamak; kayıtları LINQ ile toplamak ve JSON çıktısı üretmek.
- **Örnek akış:** Üç sentetik video kaydı için süre, izlenmiş dakika, kalan dakika ve ilerleme oranı konsolda gösterilir.
- [Ayrıntılı proje README'si](VideoIlerlemeTakip/README.md)

## Gereksinimler ve çalıştırma

Her proje .NET 10 hedefler. .NET 10 SDK kurulu olmalıdır. Komutları depo kökünden çalıştır:

- Belge Dönüştürücü: dotnet run --project .\BelgeDonusturucu\BelgeDonusturucu.csproj
- Video İlerleme Takip: dotnet run --project .\VideoIlerlemeTakip\VideoIlerlemeTakip.csproj

## Eğitim amacı ve veri sınırları

Bu projeler C# öğrenme ve deneme amacıyla hazırlanmıştır; üretim sistemlerinde kullanılmak üzere tasarlanmamıştır. Gerçek PDF veya iş belgesi okumaz, gerçek video arşivine erişmez, şirket sistemlerine ya da ağ servislerine bağlanmaz. Kodda gerçek belge, müşteri kaydı, şirket verisi, kimlik bilgisi, parola, anahtar veya kurum içi bağlantı bulunmaz.
