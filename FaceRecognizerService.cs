using OpenCvSharp;
using OpenCvSharp.Face;
using Size = OpenCvSharp.Size;

namespace YMH219_FaceDetection
{
    /// <summary>
    /// Tek bir yüz için tanıma sonucu.
    /// Distance: LBPH mesafesi (güven skoru). Değer ne kadar KÜÇÜKSE eşleşme o kadar güçlüdür.
    /// </summary>
    public record PredictionResult(string Label, double Distance, bool IsKnown);

    /// <summary>
    /// Gönüllü/yerel yüz örneklerini klasörde saklar, LBPH modeliyle eğitir ve tahmin yapar.
    /// Örnekler: &lt;örnek klasörü&gt;/&lt;etiket&gt;/*.png (100x100 gri tonlu yüz görüntüleri)
    /// </summary>
    public class FaceRecognizerService : IDisposable
    {
        public const int FaceSize = 100;

        private readonly string _samplesDir;
        private readonly double _unknownThreshold;
        private readonly Dictionary<string, List<Mat>> _samples = new(StringComparer.CurrentCultureIgnoreCase);
        private List<string> _labelNames = new();
        private LBPHFaceRecognizer? _model;

        public FaceRecognizerService(string samplesDir, double unknownThreshold = 80)
        {
            _samplesDir = samplesDir;
            _unknownThreshold = unknownThreshold;
        }

        public bool IsTrained => _model != null;
        public string SamplesDirectory => _samplesDir;
        public int LabelCount => _samples.Count;
        public int TotalSampleCount => _samples.Values.Sum(list => list.Count);

        public IReadOnlyDictionary<string, int> GetSampleCounts()
        {
            return _samples.ToDictionary(pair => pair.Key, pair => pair.Value.Count);
        }

        /// <summary>
        /// Gri tonlu görüntüden yüz bölgesini kesip modelin beklediği sabit boyuta getirir.
        /// </summary>
        public static Mat PrepareFace(Mat grayImage, Rect face)
        {
            using Mat roi = new Mat(grayImage, face);
            Mat resized = new();
            Cv2.Resize(roi, resized, new Size(FaceSize, FaceSize));
            return resized;
        }

        /// <summary>
        /// Daha önce kaydedilmiş örnekleri klasörden yükler. Okunamayan dosyalar atlanır.
        /// </summary>
        public void LoadSamples()
        {
            ClearMemory();
            if (!Directory.Exists(_samplesDir)) return;

            foreach (string labelDir in Directory.GetDirectories(_samplesDir))
            {
                string label = Path.GetFileName(labelDir);
                var list = new List<Mat>();

                foreach (string file in Directory.GetFiles(labelDir, "*.png"))
                {
                    // ImDecode, Türkçe karakter içeren yollarda da çalışır (ImRead çalışmaz).
                    Mat img = Cv2.ImDecode(File.ReadAllBytes(file), ImreadModes.Grayscale);
                    if (img.Empty())
                    {
                        img.Dispose();
                        continue;
                    }

                    if (img.Width != FaceSize || img.Height != FaceSize)
                    {
                        Mat resized = new();
                        Cv2.Resize(img, resized, new Size(FaceSize, FaceSize));
                        img.Dispose();
                        img = resized;
                    }

                    list.Add(img);
                }

                if (list.Count > 0) _samples[label] = list;
            }
        }

        /// <summary>
        /// Yeni bir yüz örneğini hem belleğe hem de etiketin klasörüne PNG olarak kaydeder.
        /// </summary>
        /// <returns>Bu etiket için toplam örnek sayısı.</returns>
        public int AddSample(Mat preparedFace, string label)
        {
            if (preparedFace.Empty())
                throw new ArgumentException("Eklenecek yüz örneği boş.");

            string safeLabel = MakeSafeFolderName(label);
            if (string.IsNullOrWhiteSpace(safeLabel))
                throw new ArgumentException("Geçerli bir etiket (ad) giriniz.");

            string labelDir = Path.Combine(_samplesDir, safeLabel);
            Directory.CreateDirectory(labelDir);

            if (!Cv2.ImEncode(".png", preparedFace, out byte[] buffer))
                throw new InvalidOperationException("Yüz örneği PNG formatına dönüştürülemedi.");

            string filePath = Path.Combine(labelDir, $"{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
            File.WriteAllBytes(filePath, buffer);

            if (!_samples.TryGetValue(safeLabel, out List<Mat>? list))
            {
                list = new List<Mat>();
                _samples[safeLabel] = list;
            }
            list.Add(preparedFace.Clone());
            return list.Count;
        }

        /// <summary>
        /// Tüm örneklerle LBPH modelini eğitir. En az iki farklı etiket gerekir.
        /// </summary>
        public void Train()
        {
            if (_samples.Count < 2)
                throw new InvalidOperationException(
                    "Modeli eğitmek için en az iki farklı etikete (kişiye) ait yüz örneği gerekir.");

            var images = new List<Mat>();
            var labels = new List<int>();
            _labelNames = _samples.Keys.ToList();

            for (int i = 0; i < _labelNames.Count; i++)
            {
                foreach (Mat sample in _samples[_labelNames[i]])
                {
                    images.Add(sample);
                    labels.Add(i);
                }
            }

            _model?.Dispose();
            _model = LBPHFaceRecognizer.Create();
            _model.Train(images, labels);
        }

        /// <summary>
        /// Hazırlanmış (100x100 gri) yüz görüntüsü için etiket ve güven skoru tahmin eder.
        /// </summary>
        public PredictionResult Predict(Mat preparedFace)
        {
            if (_model == null)
                throw new InvalidOperationException("Model henüz eğitilmedi.");

            _model.Predict(preparedFace, out int labelIndex, out double distance);

            bool isKnown = labelIndex >= 0 && labelIndex < _labelNames.Count && distance <= _unknownThreshold;
            string name = isKnown ? _labelNames[labelIndex] : "Bilinmiyor";
            return new PredictionResult(name, distance, isKnown);
        }

        /// <summary>
        /// Bellekteki ve diskteki tüm örnekleri siler, modeli sıfırlar.
        /// </summary>
        public void DeleteAllSamples()
        {
            ClearMemory();
            if (Directory.Exists(_samplesDir))
                Directory.Delete(_samplesDir, recursive: true);
        }

        /// <summary>
        /// OpenCV'nin PutText yöntemi Türkçe karakterleri çizemediği için etiketi ASCII'ye çevirir.
        /// </summary>
        public static string ToAscii(string text)
        {
            return text
                .Replace('ç', 'c').Replace('Ç', 'C')
                .Replace('ğ', 'g').Replace('Ğ', 'G')
                .Replace('ı', 'i').Replace('İ', 'I')
                .Replace('ö', 'o').Replace('Ö', 'O')
                .Replace('ş', 's').Replace('Ş', 'S')
                .Replace('ü', 'u').Replace('Ü', 'U');
        }

        private static string MakeSafeFolderName(string label)
        {
            string trimmed = label.Trim();
            foreach (char c in Path.GetInvalidFileNameChars())
                trimmed = trimmed.Replace(c, '_');
            return trimmed;
        }

        private void ClearMemory()
        {
            foreach (List<Mat> list in _samples.Values)
                foreach (Mat mat in list)
                    mat.Dispose();

            _samples.Clear();
            _labelNames.Clear();
            _model?.Dispose();
            _model = null;
        }

        public void Dispose()
        {
            ClearMemory();
        }
    }
}
