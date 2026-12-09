# Çok Dilli Sözlük ve Çeviri Uygulaması (YMH219-Translator)

Bir çeviri web servisine (MyMemory API) bağlanarak kullanıcının girdiği metni seçilen
dile çeviren Windows Forms uygulaması. İstekler HttpClient ile asenkron (async/await)
gönderilir; istek sürerken arayüz donmaz. Servisten dönen JSON cevabı
System.Text.Json ile çözümlenir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak geliştirilmiştir.

## Kullanılan Teknolojiler
- C# / .NET 9, Windows Forms
- `System.Net.Http.HttpClient` — web API çağrısı
- `System.Text.Json` (`JsonDocument`) — JSON çözümleme
- async / await, `CancellationToken` — asenkron istek ve iptal
- Ek NuGet paketi kullanılmamıştır

## Kullanılan API
**MyMemory Translation API** — ücretsiz, **anahtar (API key) gerektirmez.**
- İstek: `GET https://api.mymemory.translated.net/get?q=<metin>&langpair=<kaynak>|<hedef>`
- Kullanılan cevap alanları: `responseData.translatedText`, `responseData.match`, `responseStatus`, `responseDetails`
- API anahtarı kullanılmadığı için kaynak kodda veya depoda gizli bilgi bulunmaz.

## Kurulum ve Çalıştırma
1. Visual Studio 2022 veya üzerini ".NET masaüstü geliştirme" iş yüküyle kurun.
2. Depoyu klonlayın:
   `git clone https://github.com/Mehmetsait21/YMH219-Translator.git`
3. `Translator` klasöründeki çözümü açın ve F5 ile çalıştırın.
4. Uygulama internet bağlantısı gerektirir.

## Özellikler
- Hazır dil listesinden kaynak ve hedef dil seçimi (10 dil)
- Tek tıkla kaynak/hedef dil ve metinleri yer değiştirme (⇄)
- Asenkron çeviri: istek sürerken yükleniyor göstergesi, arayüz donmaz
- İsteği iptal etme
- Ctrl+Enter ile hızlı çeviri
- Karakter sayacı (servis sınırı 500 karakter)
- Eşleşme kalitesinin (match) gösterilmesi
- Çeviriyi panoya kopyalama
- Çeviri geçmişi: listeleme, çift tıklayınca yeniden yükleme, temizleme
- Geçmişi .txt dosyasına kaydetme
- Hata yönetimi: boş metin, aynı dil seçimi, uzun metin, internet yokluğu,
  zaman aşımı, servis hatası/limit ve beklenmeyen JSON durumlarında uygulama
  kapanmadan anlaşılır mesaj gösterilir

## Ekran Görüntüleri

### Çeviri ve Geçmiş
![Çeviri](screenshots/1.png)

### İstek Sürerken (Arayüz Donmaz)
![Asenkron istek](screenshots/2.png)

### İnternet Bağlantısı Yokken Hata Mesajı
![Çevrimdışı hata](screenshots/3.png)

## Proje Yapısı
- `CeviriServisi.cs` — API isteği, JSON çözümleme ve hataların `CeviriHatasi`'na çevrilmesi
- `CeviriModelleri.cs` — `CeviriSonucu` (record) ve `CeviriHatasi` sınıfları
- `CeviriGecmisi.cs` — Geçmiş kayıtlarının tutulması ve dosyaya yazılması
- `Dil.cs` — Dil kodu/adı ve hazır dil listesi
- `Form1.cs` — Arayüz olayları

## Bilinen Sınırlamalar / Geliştirme Notları
- MyMemory anahtarsız kullanımda günlük karakter sınırı uygular; sınır dolunca uygulama uyarı verir.
- Tek istekte en fazla 500 karakter çevrilebilir.
- MyMemory bir "çeviri hafızası" kullandığından, özellikle tek kelimelik kısa metinlerde
  kullanıcı katkılarından gelen yanlış eşleşmeler dönebilir (ör. "merhaba" için alakasız bir sonuç).
- Kaynak dil otomatik algılanmaz; doğru kaynak dilin seçilmesi gerekir.
- Çeviri geçmişi uygulama kapanınca silinir (kalıcı saklamak için .txt olarak kaydedilebilir).

## Geliştiren
- Ad Soyad: Mehmet Sait TAYŞİ
- Öğrenci No: 250541074
