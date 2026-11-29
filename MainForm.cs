using OpenCvSharp;
using OpenCvSharp.Extensions;
using CvPoint = OpenCvSharp.Point;

namespace YMH219_FaceDetection
{
    public partial class MainForm : Form
    {
        private static readonly Scalar KnownFaceColor = new(0, 220, 90);    // yeşil
        private static readonly Scalar UnknownFaceColor = new(0, 140, 255); // turuncu

        private readonly FaceDetectorService? _detector;
        private readonly FaceRecognizerService _recognizer;
        private readonly CameraCaptureService _camera = new();

        // Son işlenen ham görüntü (kamera karesi veya seçilen fotoğraf). Örnek eklemek için kullanılır.
        private Mat? _lastFrame;

        public MainForm()
        {
            InitializeComponent();

            string samplesDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "YMH219-FaceRecognition", "yuz_ornekleri");
            _recognizer = new FaceRecognizerService(samplesDir);

            try
            {
                _detector = new FaceDetectorService();
            }
            catch (Exception ex)
            {
                // Model dosyası yoksa uygulama çökmez; kullanıcı bilgilendirilir ve ilgili butonlar kapatılır.
                MessageBox.Show(ex.Message, "Model Dosyası Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnStartCamera.Enabled = false;
                btnLoadImage.Enabled = false;
                btnAddSample.Enabled = false;
                btnTrain.Enabled = false;
                lblStatus.Text = "Durum: Yüz algılama modeli yüklenemedi";
                return;
            }

            LoadSavedSamples();
        }

        // ---------------------------------------------------------------- Örnekler / Model

        private void LoadSavedSamples()
        {
            try
            {
                _recognizer.LoadSamples();
                if (_recognizer.LabelCount >= 2)
                {
                    _recognizer.Train();
                    lblStatus.Text = $"Durum: Kayıtlı örneklerle model eğitildi ({_recognizer.LabelCount} kişi, {_recognizer.TotalSampleCount} örnek)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayıtlı yüz örnekleri yüklenemedi:\n{ex.Message}", "Örnek Yükleme Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            UpdateSampleInfo();
        }

        private void UpdateSampleInfo()
        {
            var counts = _recognizer.GetSampleCounts();
            string samples = counts.Count == 0
                ? "Kayıtlı örnek yok"
                : "Örnekler: " + string.Join(", ", counts.Select(c => $"{c.Key} ({c.Value})"));

            string model = _recognizer.IsTrained ? "Model: eğitildi" : "Model: eğitilmedi";
            lblSamples.Text = $"{samples}   |   {model}";
        }

        private void btnAddSample_Click(object? sender, EventArgs e)
        {
            string label = txtLabel.Text.Trim();
            if (string.IsNullOrWhiteSpace(label))
            {
                MessageBox.Show("Lütfen örneğin ait olduğu kişinin adını (etiket) giriniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLabel.Focus();
                return;
            }

            if (_detector == null || _lastFrame == null || _lastFrame.Empty())
            {
                MessageBox.Show("Önce kamerayı başlatın veya bir fotoğraf seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using Mat gray = _detector.PrepareGray(_lastFrame);
                Rect[] faces = _detector.DetectFaces(gray);
                if (faces.Length == 0)
                {
                    MessageBox.Show("Görüntüde yüz bulunamadı. Kameraya düz bakarak tekrar deneyin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Birden fazla yüz varsa en büyük (kameraya en yakın) yüz örnek olarak alınır.
                Rect largest = faces.MaxBy(f => f.Width * f.Height);
                using Mat face = FaceRecognizerService.PrepareFace(gray, largest);
                int count = _recognizer.AddSample(face, label);

                UpdateSampleInfo();
                string note = faces.Length > 1 ? " (birden fazla yüz vardı, en büyüğü alındı)" : "";
                lblStatus.Text = $"Durum: '{label}' için örnek eklendi — toplam {count}{note}. Ekledikten sonra modeli yeniden eğitin.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Örnek eklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTrain_Click(object? sender, EventArgs e)
        {
            try
            {
                _recognizer.Train();
                UpdateSampleInfo();
                lblStatus.Text = $"Durum: Model eğitildi ({_recognizer.LabelCount} kişi, {_recognizer.TotalSampleCount} örnek)";

                // Fotoğraf modundaysa sonuçlar hemen görünsün diye görüntü yeniden işlenir.
                if (!frameTimer.Enabled && _lastFrame != null)
                    ProcessAndShow(_lastFrame);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Eğitim Yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Model eğitilirken hata oluştu:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteSamples_Click(object? sender, EventArgs e)
        {
            if (_recognizer.TotalSampleCount == 0)
            {
                MessageBox.Show("Silinecek örnek bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var answer = MessageBox.Show("Kaydedilmiş tüm yüz örnekleri ve eğitilmiş model silinecek. Emin misiniz?",
                "Örnekleri Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                _recognizer.DeleteAllSamples();
                UpdateSampleInfo();
                lblPrediction.Text = "Tahmin: —";
                lblStatus.Text = "Durum: Tüm yüz örnekleri silindi";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Örnekler silinemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------- Görüntü işleme

        /// <summary>
        /// Görüntüdeki yüzleri bulur, model eğitildiyse her yüz için etiket ve skor tahmin eder,
        /// sonucu PictureBox'ta gösterir.
        /// </summary>
        private void ProcessAndShow(Mat frame)
        {
            if (_detector == null) return;

            if (!ReferenceEquals(frame, _lastFrame))
            {
                _lastFrame?.Dispose();
                _lastFrame = frame.Clone();
            }
            Mat source = _lastFrame!;

            using Mat gray = _detector.PrepareGray(source);
            Rect[] faces = _detector.DetectFaces(gray);
            using Mat output = source.Clone();
            var predictions = new List<string>();

            for (int i = 0; i < faces.Length; i++)
            {
                Rect face = faces[i];
                string text = $"Yuz #{i + 1}";
                Scalar color = KnownFaceColor;

                if (_recognizer.IsTrained)
                {
                    using Mat preparedFace = FaceRecognizerService.PrepareFace(gray, face);
                    PredictionResult result = _recognizer.Predict(preparedFace);

                    text = $"{FaceRecognizerService.ToAscii(result.Label)} ({result.Distance:F0})";
                    color = result.IsKnown ? KnownFaceColor : UnknownFaceColor;
                    predictions.Add($"{result.Label} (skor: {result.Distance:F1})");
                }

                Cv2.Rectangle(output, face, color, 2);
                Cv2.PutText(output, text, new CvPoint(face.X, Math.Max(face.Y - 8, 15)),
                    HersheyFonts.HersheySimplex, 0.65, color, 2);
            }

            UpdateDisplay(output, faces.Length);

            if (!_recognizer.IsTrained)
                lblPrediction.Text = "Tahmin: model eğitilmedi (en az 2 kişi için örnek ekleyip 'Modeli Eğit'e basın)";
            else if (predictions.Count == 0)
                lblPrediction.Text = "Tahmin: yüz yok";
            else
                lblPrediction.Text = "Tahmin: " + string.Join("  •  ", predictions);
        }

        private void UpdateDisplay(Mat processedFrame, int faceCount)
        {
            Bitmap newBitmap = BitmapConverter.ToBitmap(processedFrame);
            Image? oldImage = picDisplay.Image;
            picDisplay.Image = newBitmap;
            oldImage?.Dispose();

            lblFaceCount.Text = $"Yüz: {faceCount}";
            btnSaveImage.Enabled = true;
        }

        // ---------------------------------------------------------------- Kamera

        private void btnStartCamera_Click(object? sender, EventArgs e)
        {
            try
            {
                _camera.Start(0);
                frameTimer.Start();
                btnStartCamera.Enabled = false;
                btnStopCamera.Enabled = true;
                btnLoadImage.Enabled = false;
                lblStatus.Text = "Durum: Canlı kamera açık — yüz algılama/tanıma aktif";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStatus.Text = "Durum: Kamera açılamadı";
            }
        }

        private void btnStopCamera_Click(object? sender, EventArgs e)
        {
            StopCameraSession();
            lblStatus.Text = "Durum: Kamera durduruldu";
        }

        private void StopCameraSession()
        {
            frameTimer.Stop();
            _camera.Stop();
            btnStartCamera.Enabled = _detector != null;
            btnStopCamera.Enabled = false;
            btnLoadImage.Enabled = _detector != null;
        }

        private void frameTimer_Tick(object? sender, EventArgs e)
        {
            using Mat? frame = _camera.ReadFrame();
            if (frame == null) return;

            try
            {
                ProcessAndShow(frame);
            }
            catch (Exception ex)
            {
                StopCameraSession();
                MessageBox.Show($"Görüntü işlenirken hata oluştu:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------- Dosya işlemleri

        private void btnLoadImage_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new()
            {
                Title = "Yüz Algılama İçin Görsel Seçin",
                Filter = "Görsel Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                // ImRead Türkçe karakterli yolları (ör. Masaüstü) okuyamadığı için dosya byte olarak okunur.
                using Mat image = Cv2.ImDecode(File.ReadAllBytes(ofd.FileName), ImreadModes.Color);
                if (image.Empty())
                    throw new InvalidOperationException("Seçilen görsel dosyası okunamadı.");

                ProcessAndShow(image);
                lblStatus.Text = $"Durum: '{Path.GetFileName(ofd.FileName)}' analiz edildi — {lblFaceCount.Text}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Görsel Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveImage_Click(object? sender, EventArgs e)
        {
            if (picDisplay.Image == null) return;

            using SaveFileDialog sfd = new()
            {
                Title = "İşlenmiş Görüntüyü Kaydet",
                Filter = "PNG Görseli (*.png)|*.png|JPEG Görseli (*.jpg)|*.jpg",
                FileName = "yuz_tanima.png"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var format = Path.GetExtension(sfd.FileName).Equals(".jpg", StringComparison.OrdinalIgnoreCase)
                    ? System.Drawing.Imaging.ImageFormat.Jpeg
                    : System.Drawing.Imaging.ImageFormat.Png;
                picDisplay.Image.Save(sfd.FileName, format);
                lblStatus.Text = $"Durum: Görsel kaydedildi -> {Path.GetFileName(sfd.FileName)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Görsel kaydedilemedi:\n{ex.Message}", "Kayıt Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            StopCameraSession();

            Image? oldImage = picDisplay.Image;
            picDisplay.Image = null;
            oldImage?.Dispose();

            _lastFrame?.Dispose();
            _lastFrame = null;

            lblFaceCount.Text = "Yüz: 0";
            lblPrediction.Text = "Tahmin: —";
            btnSaveImage.Enabled = false;
            lblStatus.Text = "Durum: Ekran temizlendi";
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            frameTimer.Stop();
            _camera.Dispose();
            _detector?.Dispose();
            _recognizer.Dispose();
            _lastFrame?.Dispose();
            picDisplay.Image?.Dispose();
        }
    }
}
