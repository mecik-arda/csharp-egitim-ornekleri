using System.Text.Json;

var videos = new List<VideoRecord>
{
    new("Örnek eğitim videosu A", 48, 21),
    new("Örnek eğitim videosu B", 36, 14),
    new("Örnek eğitim videosu C", 52, 0)
};

Console.WriteLine("VIDEO İZLEME DURUMU");
Console.WriteLine(new string('-', 58));

foreach (var video in videos)
{
    Console.WriteLine($"{video.Title,-32} {video.ViewedMinutes,3}/{video.DurationMinutes,3} dk  %{video.CompletionPercentage,5:0.0}  Kalan: {video.RemainingMinutes} dk");
}

var totalDuration = videos.Sum(video => video.DurationMinutes);
var totalViewed = videos.Sum(video => video.ViewedMinutes);
var totalRemaining = videos.Sum(video => video.RemainingMinutes);

Console.WriteLine(new string('-', 58));
Console.WriteLine($"Toplam izlenen: {totalViewed} dk / {totalDuration} dk");
Console.WriteLine($"Toplam kalan: {totalRemaining} dk");
Console.WriteLine();
Console.WriteLine("SAHTE VERİ JSON ÖRNEĞİ");
Console.WriteLine(JsonSerializer.Serialize(videos, new JsonSerializerOptions { WriteIndented = true }));

public sealed record VideoRecord(string Title, int DurationMinutes, int ViewedMinutes)
{
    public int RemainingMinutes => Math.Max(DurationMinutes - ViewedMinutes, 0);

    public double CompletionPercentage => DurationMinutes <= 0
        ? 0
        : Math.Round(ViewedMinutes * 100.0 / DurationMinutes, 1);
}
