using System.Net;
using System.Text.Json;

namespace Translator
{
    // MyMemory çeviri API'si ile iletişimi kapsülleyen servis sınıfı
    public class CeviriServisi
    {
        public const int MaksimumKarakter = 500;   // Servis tek istekte en fazla 500 karakter kabul eder

        // HttpClient uygulama boyunca tek örnek olarak kullanılır
        private static readonly HttpClient istemci = new HttpClient
        {
            BaseAddress = new Uri("https://api.mymemory.translated.net/"),
            Timeout = TimeSpan.FromSeconds(15)
        };

        // Metni asenkron olarak çevirir; sorun olursa CeviriHatasi fırlatır
        public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef,
                                                   CancellationToken iptal = default)
        {
            metin = metin.Trim();
            if (metin == "")
                throw new CeviriHatasi("Çevrilecek bir metin girin.");
            if (metin.Length > MaksimumKarakter)
                throw new CeviriHatasi($"Metin en fazla {MaksimumKarakter} karakter olabilir (şu an {metin.Length}).");
            if (kaynak.Kod == hedef.Kod)
                throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz.");

            string adres = $"get?q={Uri.EscapeDataString(metin)}" +
                           $"&langpair={Uri.EscapeDataString(kaynak.Kod + "|" + hedef.Kod)}";

            string json;
            try
            {
                using var cevap = await istemci.GetAsync(adres, iptal);
                if (cevap.StatusCode == HttpStatusCode.TooManyRequests)
                    throw new CeviriHatasi("Servisin günlük kullanım limiti doldu. Daha sonra tekrar deneyin.");
                cevap.EnsureSuccessStatusCode();
                json = await cevap.Content.ReadAsStringAsync(iptal);
            }
            catch (HttpRequestException ex)
            {
                string mesaj = ex.StatusCode == null
                    ? "Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edin."
                    : $"Çeviri servisi hata döndürdü ({(int)ex.StatusCode}). Daha sonra tekrar deneyin.";
                throw new CeviriHatasi(mesaj, ex);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                throw new CeviriHatasi("Servis zamanında yanıt vermedi (zaman aşımı). Tekrar deneyin.", ex);
            }

            return CevabiCoz(json, metin, kaynak, hedef);
        }

        // JSON örneği: { "responseData": { "translatedText": "Merhaba", "match": 1 }, "responseStatus": 200 }
        private static CeviriSonucu CevabiCoz(string json, string metin, Dil kaynak, Dil hedef)
        {
            try
            {
                using var belge = JsonDocument.Parse(json);
                var kok = belge.RootElement;

                int durum = SayiOku(kok.GetProperty("responseStatus"));
                var veri = kok.GetProperty("responseData");
                string ceviri = WebUtility.HtmlDecode(veri.GetProperty("translatedText").GetString() ?? "");

                if (durum != 200)
                {
                    string ayrinti = kok.TryGetProperty("responseDetails", out var d) ? d.ToString() : "";
                    throw new CeviriHatasi(durum == 429
                        ? "Servisin günlük kullanım limiti doldu."
                        : $"Servis isteği reddetti ({durum}): {(ayrinti != "" ? ayrinti : ceviri)}");
                }
                if (string.IsNullOrWhiteSpace(ceviri))
                    throw new CeviriHatasi("Servis boş bir çeviri döndürdü.");

                double eslesme = veri.TryGetProperty("match", out var m) && m.ValueKind == JsonValueKind.Number
                    ? m.GetDouble() : 0;

                return new CeviriSonucu(kaynak, hedef, metin, ceviri, eslesme, DateTime.Now);
            }
            catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                throw new CeviriHatasi("Servisten beklenmeyen bir cevap geldi.", ex);
            }
        }

        // responseStatus bazen sayı (200), bazen metin ("403") olarak gelir
        private static int SayiOku(JsonElement e) =>
            e.ValueKind == JsonValueKind.Number ? e.GetInt32()
            : int.TryParse(e.GetString(), out int n) ? n : 0;
    }
}