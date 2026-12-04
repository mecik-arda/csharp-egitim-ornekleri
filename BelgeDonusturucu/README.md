# Belge Dönüştürücü — Eğitim Örneği

## Proje bilgileri

- **Oluşturulma tarihi:** 2026-12-03.
- **GitHub'da ilk yayın tarihi:** 2026-12-04.
- **Uygulama türü:** .NET 10 konsol uygulaması.
- **Amaç:** C# öğrenimi için sentetik belge kayıtları üzerinde modelleme, doğrulama, JSON ve asenkron akış örneği sunmak.

Tarih, 2026-12-03 günlük çalışma kaydındaki proje çalışmasına dayanır; dosya sistemi zaman damgası kullanılmamıştır.

## Neler gösteriliyor?

- DocumentInfo adlı record ile belge bilgisini modelleme.
- List<T> ve foreach ile kayıt koleksiyonunu işleme.
- Dosya adı, belge türü ve sayfa sayısı için temel doğrulama.
- Hata listesini döndürerek geçersiz kaydı ayrı ele alma.
- System.Text.Json ile JSON serileştirme ve geri okuma.
- async/await ve Task.Delay ile zararsız işlem simülasyonu.

## Örnek çalışma akışı

1. İki sentetik kayıt oluşturulur: üç sayfalı örnek fatura ve sıfır sayfalı örnek irsaliye.
2. Kayıtlar girintili JSON metnine dönüştürülür ve yeniden okunur.
3. Geçerli kayıt asenkron işlem simülasyonuna alınır.
4. Sayfa sayısı sıfır olan kayıt doğrulama hatasıyla reddedilir.

Örnek dosya adları ve belge türleri yalnızca demo değerleridir; uygulama bu dosyaları açmaz veya okumaz.

## Çalıştırma

.NET 10 SDK ile proje klasöründe dotnet run komutunu çalıştır.

## Veri ve kullanım sınırları

Uygulama dosya sisteminden belge okumaz, ağ isteği yapmaz ve şirket/ERP sistemlerine bağlanmaz. Kod eğitim ve deneme içindir; gerçek belgeler, müşteri bilgileri veya gizli şirket verileriyle kullanılmamalıdır. Üretim sistemi olarak tasarlanmamıştır.
