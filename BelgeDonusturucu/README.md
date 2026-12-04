# Belge Dönüştürücü — Eğitim Örneği

C# temellerini çalışmak için sahte belge kayıtlarıyla hazırlanmış bağımsız konsol uygulamasıdır. Gerçek PDF/iş belgesi okumaz, ağ servisine veya şirket sistemine bağlanmaz.

Örnekte `record` ile veri modeli, `List<T>` ve `foreach`, doğrulama metodu, JSON serileştirme/geri okuma ve `Task.Delay` ile `async`/`await` akışı gösterilir. Sıfır sayfalı sahte kayıt doğrulama hatasıyla ele alınır.

```powershell
dotnet run --project .\BelgeDonusturucu.csproj
```

Bütün veriler sentetiktir. Eğitim amaçlıdır; üretimde kullanım için tasarlanmamıştır.
