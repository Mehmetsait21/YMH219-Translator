namespace Translator
{
    // Yapılan çevirileri tutar ve dosyaya kaydeder
    public class CeviriGecmisi
    {
        private readonly List<CeviriSonucu> kayitlar = new();

        public IReadOnlyList<CeviriSonucu> Kayitlar => kayitlar;

        public void Ekle(CeviriSonucu sonuc) => kayitlar.Insert(0, sonuc);   // En yeni en üstte
        public void Temizle() => kayitlar.Clear();

        public void DosyayaKaydet(string yol)
        {
            using var yazici = new StreamWriter(yol);
            yazici.WriteLine("YMH219 Translator - Çeviri Geçmişi");
            yazici.WriteLine($"Kaydedilme: {DateTime.Now:dd.MM.yyyy HH:mm}");
            yazici.WriteLine(new string('=', 60));

            foreach (var k in kayitlar)
            {
                yazici.WriteLine($"[{k.Zaman:dd.MM.yyyy HH:mm:ss}]  {k.Kaynak.Ad} → {k.Hedef.Ad}  (eşleşme: %{k.Eslesme * 100:0})");
                yazici.WriteLine("Kaynak : " + k.KaynakMetin);
                yazici.WriteLine("Çeviri : " + k.Ceviri);
                yazici.WriteLine(new string('-', 60));
            }
        }
    }
}