# YMH219 - Yüz Tespiti (Face Detection) Uygulaması

**Öğrenci:** Büşra Yeşilbulut  
**Öğrenci No:** 240541094  
**Ders:** YMH219 - Nesne Tabanlı Programlama  

---

## Proje Özeti

Bu proje, **C# (.NET 10) Windows Forms** ve **OpenCvSharp4** kütüphanesi kullanılarak geliştirilmiş, hem **canlı web kamerası akışı** hem de **statik görsel dosyaları** üzerinde gerçek zamanlı insan yüzü tespiti yapabilen bir masaüstü uygulamasıdır. Uygulama, **Haar Cascade (`haarcascade_frontalface_default.xml`)** sınıflandırıcı modelini kullanarak görüntü karelerindeki yüz bölgelerini tespit eder, yeşil çerçeve ve numara etiketiyle işaretler ve işlenmiş görüntünün diske kaydedilmesine olanak tanır.

---

## Mimari ve Nesne Tabanlı Programlama (OOP) Yapısı

| Sınıf / Dosya | Sorumluluk |
| :--- | :--- |
| **`FaceDetectorService.cs`** | Haar Cascade modelini yükler; gelen `Mat` karesini gri tonlamaya çevirip histogram eşitleme (`EqualizeHist`) uygular, `DetectMultiScale` ile yüz koordinatlarını bulur ve çerçeve/etiket çizimini gerçekleştirir. `IDisposable` arayüzü ile doğal OpenCV bellek kaynaklarını serbest bırakır. |
| **`CameraCaptureService.cs`** | `VideoCapture` (DirectShow) üzerinden web kamerası oturumunu başlatır, kareleri güvenli şekilde okur (`ReadFrame`) ve kamera kapatıldığında donanım kaynağını serbest bırakır. |
| **`MainForm.cs` & `MainForm.Designer.cs`** | Canlı kamera zamanlayıcısını (`Timer`), dosya seçme/kaydetme diyaloglarını ve işlenmiş `Mat` karelerinin `PictureBox` üzerinde görüntülenmesini yönetir. |

---

## Özellikler

- **Canlı Kamera Yüz Tespiti:** 30 FPS (`33 ms` aralıklı zamanlayıcı) ile web kamerasından anlık görüntü akışı üzerinde gerçek zamanlı yüz algılama.
- **Fotoğraftan Yüz Bulma:** `.jpg`, `.jpeg`, `.png` ve `.bmp` formatındaki görsellerde tekli veya çoklu yüz tespiti.
- **Canlı Sayaç ve Durum Çubuğu:** Algılanan toplam yüz sayısını (`Yüz: N`) ve aktif işlem durumunu anlık raporlama.
- **İşlenmiş Görüntüyü Kaydetme:** Üzerine yüz çerçeveleri çizilmiş görüntüyü `.png` veya `.jpg` olarak dışa aktarma.
- **Bellek Güvenliği (`IDisposable`):** Her kare dönüşümünde eski `Bitmap` ve `Mat` nesnelerinin `Dispose()` edilmesiyle bellek sızıntılarının önlenmesi.

---

## Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/busrayesilbulut1/YMH219-FaceDetection.git
   cd YMH219-FaceDetection
   ```
2. Uygulamayı derleyip başlatın:
   ```bash
   dotnet run
   ```

---

## Ekran Görüntüleri

### 1. Fotoğraftan Yüz Tespiti
![Fotoğraftan Yüz Tespiti](screenshots/ekran1.png)

### 2. Canlı Kamera ile Gerçek Zamanlı Yüz Tespiti
![Canlı Kamera Yüz Tespiti](screenshots/ekran2.png)
