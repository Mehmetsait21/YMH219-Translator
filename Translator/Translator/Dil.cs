namespace Translator
{
    // Bir dili temsil eder: API'nin beklediği kod + ekranda görünen ad
    public record Dil(string Kod, string Ad)
    {
        public override string ToString() => $"{Ad} ({Kod})";

        // Hazır dil listesi (menüden kolay seçim için)
        public static IReadOnlyList<Dil> Tumu { get; } = new List<Dil>
        {
            new("tr", "Türkçe"),
            new("en", "İngilizce"),
            new("de", "Almanca"),
            new("fr", "Fransızca"),
            new("es", "İspanyolca"),
            new("it", "İtalyanca"),
            new("ru", "Rusça"),
            new("ar", "Arapça"),
            new("ja", "Japonca"),
            new("zh-CN", "Çince")
        };
    }
}