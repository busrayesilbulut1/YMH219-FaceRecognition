# YMH219 - Yüz Algılama ve Tanıma Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# Windows Forms ve **OpenCvSharp4** kullanılarak geliştirilmiş yüz algılama ve tanıma uygulamasıdır. Kameradan veya seçilen bir görüntüden alınan karelerde yüzler **Haar Cascade** ile bulunur ve dikdörtgenle işaretlenir. Kullanıcının eklediği gönüllü/yerel yüz örnekleriyle eğitilen **LBPH** modeli, her yüz için tahmin edilen kişiyi (etiketi) ve güven skorunu gösterir.

- **Öğrenci Adı Soyadı:** Büşra Yeşilbulut
- **Öğrenci Numarası:** 240541094

## Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET 10, Windows Forms
- `OpenCvSharp4.Windows`: OpenCV ve Windows için yerel kütüphaneler (yüz algılama `CascadeClassifier`, yüz tanıma `LBPHFaceRecognizer`)
- `OpenCvSharp4.Extensions`: OpenCV `Mat` görüntülerini `Bitmap`'e çevirme (`BitmapConverter`)
- Model dosyası: `haarcascade_frontalface_default.xml` (OpenCV ile gelen hazır yüz algılama modeli)

## Proje Yapısı

| Dosya | Sorumluluk |
|---|---|
| `FaceDetectorService.cs` | Haar Cascade modelini yükler, görüntüyü gri tonlamaya çevirir ve yüzlerin konumlarını bulur. |
| `FaceRecognizerService.cs` | Yüz örneklerini etiket klasörlerinde saklar, LBPH modelini eğitir, etiket ve güven skoru tahmin eder. |
| `CameraCaptureService.cs` | Web kamerasını açar, kareleri okur ve kamerayı serbest bırakır. |
| `MainForm.cs` | Arayüz olayları: kamera, görüntü seçme, örnek ekleme, eğitim, sonuçların gösterilmesi. |

Tüm servis sınıfları `IDisposable` arayüzünü uygular; OpenCV nesneleri kullanıldıktan sonra serbest bırakılır.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows, .NET 10 SDK veya .NET 10'u destekleyen Visual Studio (ör. Visual Studio 2026) ve canlı mod için bir web kamerası.

### Visual Studio ile

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/busrayesilbulut1/YMH219-FaceRecognition.git
   ```
2. `YMH219-FaceDetection.slnx` dosyasını Visual Studio ile açın. NuGet paketleri derleme sırasında otomatik geri yüklenir.
3. `F5` ile uygulamayı çalıştırın.

### Terminal ile

```bash
cd YMH219-FaceRecognition
dotnet run
```

## Kullanım: Tanıma Demosu

1. **Kamerayı Başlat**'a tıklayın (veya **Görüntü Seç** ile bir fotoğraf açın).
2. *Etiket (Ad)* kutusuna kişinin adını yazın (ör. `Büşra`) ve farklı açı/ifadelerde **Örnek Ekle**'ye birkaç kez (5–10 kez) basın.
3. İkinci kişi için (gönüllü bir arkadaş veya farklı bir etiket) aynı işlemi tekrarlayın.
4. **Modeli Eğit**'e tıklayın. En az iki farklı etiket gerekir.
5. Artık her yüzün üzerinde tahmin edilen ad ve skor görünür; alt satırda da `Tahmin: Büşra (skor: 42.3)` biçiminde gösterilir.

**Güven skoru:** LBPH mesafesidir; değer **ne kadar düşükse eşleşme o kadar güçlüdür**. Skor 80'in üzerindeyse yüz **"Bilinmiyor"** olarak işaretlenir (turuncu çerçeve).

Örnekler `%LOCALAPPDATA%\YMH219-FaceRecognition\yuz_ornekleri\<etiket>\` klasörüne 100×100 gri PNG olarak kaydedilir ve uygulama açılırken otomatik yüklenip model yeniden eğitilir. **Örnekleri Sil** butonu tüm örnekleri ve modeli kaldırır.

## Temel Özellikler

- Canlı kamera görüntüsünde (yaklaşık 30 kare/sn) ve seçilen fotoğraflarda yüz algılama
- Aynı karede birden fazla yüzü dikdörtgenle işaretleme
- Etiketli yüz örneği ekleme ve örnekleri klasörde saklama (basit eğitim ekranı)
- LBPH ile yüz tanıma; tahmin edilen etiket ve güven skorunun hem görüntüde hem arayüzde gösterilmesi
- Tanınmayan yüzler için "Bilinmiyor" etiketi
- İşlenmiş görüntüyü `.png` / `.jpg` olarak kaydetme
- Durum satırıyla aktif işlemin gösterilmesi

### Hata Yönetimi

- **Model dosyası bulunamazsa** uygulama çökmez; kullanıcıya hata mesajı gösterilir ve kamera/görüntü butonları devre dışı kalır.
- **Kamera açılamazsa** (bağlı değil veya başka uygulama kullanıyor) uyarı verilir.
- Okunamayan görsel, yüz bulunamayan kare, boş etiket ve tek etiketle eğitim denemesi için açıklayıcı mesajlar gösterilir.
- Türkçe karakter içeren dosya yolları (ör. `Masaüstü`) desteklenir.

## Ekran Görüntüleri

**Canlı kamerada tanıma: Büşra etiketi**

![Canlı kamerada tanıma: Büşra etiketi](screenshots/ekran1.png)

**Canlı kamerada tanıma: Büşra_Bagli etiketi**

![Canlı kamerada tanıma: Büşra_Bagli etiketi](screenshots/ekran2.png)

## Kapsam ve Güvenlik

Bu uygulama yalnızca ders kapsamında, **kendi yüzüm ve izin veren gönüllülerin** örnekleriyle yerel olarak kullanılmıştır. Yüz örnekleri yalnızca kullanıcının bilgisayarında saklanır, hiçbir yere gönderilmez ve depoya yüklenmez. Uygulama izinsiz kimlik takibi veya gizli görüntü toplama amacıyla kullanılmamalıdır.

## Bilinen Sınırlamalar / Geliştirme Notları

- Haar Cascade yalnızca **önden bakan** yüzlerde iyi çalışır; profil, eğik açı, gözlük yansıması veya düşük ışıkta bazı yüzler algılanmayabilir.
- LBPH, az sayıda örnekle çalışan basit bir yöntemdir; ışık ve açı değişimlerinde yanlış tahmin yapabilir. Doğruluk, her kişi için eklenen örnek sayısı ve çeşitliliğiyle artar.
- "Bilinmiyor" eşiği (80) sabittir; farklı kamera/ışık koşullarında ayar gerektirebilir.
- OpenCV'nin yazı çizimi Türkçe karakter desteklemediği için görüntü üzerindeki etiketlerde Türkçe harfler sadeleştirilir (ş→s, ü→u); arayüzdeki tahmin satırında tam ad gösterilir.
- Yalnızca Windows'ta çalışır.

**Olası geliştirmeler:** derin öğrenme tabanlı yüz algılama (DNN), eşik değerinin arayüzden ayarlanması, algılanan yüzleri otomatik olarak ayrı klasöre kaydetme.
