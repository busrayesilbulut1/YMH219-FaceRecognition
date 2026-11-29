using OpenCvSharp;
using Size = OpenCvSharp.Size;

namespace YMH219_FaceDetection
{
    /// <summary>
    /// Haar Cascade modeliyle görüntüdeki yüz bölgelerini bulur.
    /// </summary>
    public class FaceDetectorService : IDisposable
    {
        private readonly CascadeClassifier _faceCascade;

        public FaceDetectorService(string cascadeFileName = "haarcascade_frontalface_default.xml")
        {
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, cascadeFileName);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"Haar Cascade model dosyası bulunamadı:\n{fullPath}");

            _faceCascade = new CascadeClassifier(fullPath);
            if (_faceCascade.Empty())
            {
                _faceCascade.Dispose();
                throw new InvalidOperationException("Haar Cascade sınıflandırıcısı yüklenemedi. Model dosyası bozuk olabilir.");
            }
        }

        /// <summary>
        /// Renkli (BGR) görüntüyü gri tonlamaya çevirir ve histogram eşitleme uygular.
        /// Dönen Mat'in Dispose edilmesi çağıranın sorumluluğundadır.
        /// </summary>
        public Mat PrepareGray(Mat bgrImage)
        {
            if (bgrImage.Empty())
                throw new ArgumentException("İşlenecek görüntü karesi boş.");

            Mat gray = new();
            Cv2.CvtColor(bgrImage, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gray, gray);
            return gray;
        }

        /// <summary>
        /// Gri tonlu görüntüdeki tüm yüzlerin konumlarını döndürür.
        /// </summary>
        public Rect[] DetectFaces(Mat grayImage)
        {
            return _faceCascade.DetectMultiScale(
                image: grayImage,
                scaleFactor: 1.1,
                minNeighbors: 5,
                flags: HaarDetectionTypes.ScaleImage,
                minSize: new Size(40, 40)
            );
        }

        public void Dispose()
        {
            _faceCascade.Dispose();
        }
    }
}
