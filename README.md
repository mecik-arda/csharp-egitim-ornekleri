# C# Eğitim Örnekleri

Bu depo, C# öğrenimini desteklemek amacıyla hazırlanmış iki bağımsız .NET konsol örneği içerir. Tüm girdiler sentetiktir; gerçek belge, müşteri kaydı, şirket verisi, kimlik bilgisi veya kurum içi bağlantı içermez. Örnekler eğitim ve deneme içindir; üretim sistemlerinde kullanılmak üzere tasarlanmamıştır.

## Projeler

- [Belge Dönüştürücü](BelgeDonusturucu/README.md): sahte belge kayıtlarıyla modelleme, doğrulama, JSON serileştirme ve asenkron akış örneği.
- [Video İlerleme Takip](VideoIlerlemeTakip/README.md): sentetik sürelerle kalan dakika ve tamamlanma yüzdesi hesaplama örneği.

## Gereksinim

.NET 10 SDK.

## Çalıştırma

Her örneği kendi klasöründen çalıştır:

```powershell
dotnet run --project .\BelgeDonusturucu\BelgeDonusturucu.csproj
dotnet run --project .\VideoIlerlemeTakip\VideoIlerlemeTakip.csproj
```

## Veri ve gizlilik

Kod yalnızca örnek değerlerle çalışır. Gerçek şirket/kişi verisi, üretim endpoint'i, parola, anahtar, yerel dosya yolu veya bağlantı ayarı eklenmemiştir. Kendi alıştırmalarında da hassas verileri ekleme.
