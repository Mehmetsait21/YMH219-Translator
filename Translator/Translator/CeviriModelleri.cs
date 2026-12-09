namespace Translator
{
    // Tek bir çeviri işleminin sonucu
    public record CeviriSonucu(Dil Kaynak, Dil Hedef, string KaynakMetin,
                               string Ceviri, double Eslesme, DateTime Zaman)
    {
        // Geçmiş listesinde görünecek kısa satır
        public override string ToString() =>
            $"[{Zaman:HH:mm}] {Kaynak.Kod}→{Hedef.Kod}: {Kisalt(KaynakMetin)} → {Kisalt(Ceviri)}";

        private static string Kisalt(string s)
        {
            s = s.Replace("\r", " ").Replace("\n", " ");
            return s.Length <= 30 ? s : s[..30] + "…";
        }
    }

    // Kullanıcıya gösterilecek anlaşılır hata (ağ, servis veya girdi hatası)
    public class CeviriHatasi : Exception
    {
        public CeviriHatasi(string mesaj, Exception? icHata = null) : base(mesaj, icHata) { }
    }
}