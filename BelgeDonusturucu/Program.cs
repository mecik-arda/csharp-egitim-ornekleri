using System.Text.Json;

namespace BelgeDonusturucu;

internal sealed record DocumentInfo(string FileName, string DocumentType, int PageCount);

internal static class Program
{
    private static async Task Main()
    {
        // Yalnızca alıştırma için sahte veriler; gerçek belge veya müşteri bilgisi kullanma.
        var sampleDocuments = new List<DocumentInfo>
        {
            new("ornek-fatura-001.pdf", "Fatura", 3),
            new("ornek-irsaliye-002.pdf", "İrsaliye", 0)
        };

        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(sampleDocuments, jsonOptions);
        Console.WriteLine("JSON çıktısı:");
        Console.WriteLine(json);

        List<DocumentInfo> documents =
            JsonSerializer.Deserialize<List<DocumentInfo>>(json) ?? [];

        foreach (DocumentInfo document in documents)
        {
            IReadOnlyList<string> errors = ValidateDocument(document);
            if (errors.Count > 0)
            {
                Console.WriteLine($"Reddedildi: {document.FileName}");
                foreach (string error in errors)
                {
                    Console.WriteLine($"- {error}");
                }

                continue;
            }

            await ProcessDocumentAsync(document);
        }
    }

    private static IReadOnlyList<string> ValidateDocument(DocumentInfo document)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(document.FileName))
        {
            errors.Add("Dosya adı boş olamaz.");
        }

        if (string.IsNullOrWhiteSpace(document.DocumentType))
        {
            errors.Add("Belge türü boş olamaz.");
        }

        if (document.PageCount <= 0)
        {
            errors.Add("Sayfa sayısı sıfırdan büyük olmalıdır.");
        }

        return errors;
    }

    private static async Task ProcessDocumentAsync(DocumentInfo document)
    {
        // Ağ, şirket servisi veya dosya okuma yok; async/await için zararsız simülasyon.
        await Task.Delay(200);
        Console.WriteLine($"Hazır: {document.FileName} ({document.DocumentType}, {document.PageCount} sayfa)");
    }
}
