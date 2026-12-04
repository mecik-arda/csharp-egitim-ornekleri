# Video İlerleme Takip — Eğitim Örneği

## Proje bilgileri

- **Oluşturulma tarihi:** 2026-12-04.
- **GitHub'da ilk yayın tarihi:** 2026-12-04.
- **Uygulama türü:** .NET 10 konsol uygulaması.
- **Amaç:** C# öğrenimi için süre ve izlenmiş dakika bilgilerini kullanarak kalan süreyi ve video tamamlanma yüzdesini hesaplamak.

Tarih, 2026-12-04 günlük çalışma kaydındaki proje çalışmasına dayanır; dosya sistemi zaman damgası kullanılmamıştır.

## Neler gösteriliyor?

- VideoRecord adlı record ile video bilgilerini modelleme.
- List<T> ile birden fazla video kaydını saklama ve foreach ile yazdırma.
- Hesaplanan özelliklerle kalan dakikayı ve tamamlanma yüzdesini üretme.
- Math.Max ile kalan süreyi sıfırın altına düşürmeme.
- Math.Round ile yüzdeyi bir ondalık basamağa yuvarlama.
- LINQ Sum ile toplam süreleri hesaplama.
- System.Text.Json ile örnek kayıtları JSON olarak gösterme.

## Örnek veriler ve beklenen hesaplar

Uygulama üç sentetik kayıt kullanır:

- 48 dakika uzunluk, 21 dakika izlenmiş: 27 dakika kalır.
- 36 dakika uzunluk, 14 dakika izlenmiş: 22 dakika kalır.
- 52 dakika uzunluk, 0 dakika izlenmiş: 52 dakika kalır.

Toplam örnek süre 136 dakika, izlenmiş süre 35 dakika ve kalan süre 101 dakikadır. Bu sayılar gerçek videoların izleme durumunu göstermez.

## Çalıştırma

.NET 10 SDK ile proje klasöründe dotnet run komutunu çalıştır.

## Veri ve kullanım sınırları

Uygulama yalnızca kaynak koda yazılmış sentetik değerleri işler; gerçek video dosyalarını, arşivleri veya kullanıcı izleme geçmişini taramaz. Dış servise veya şirket sistemine bağlanmaz. Eğitim ve deneme amacıyla hazırlanmıştır; üretim sistemi olarak tasarlanmamıştır.
