using OpenCvSharp;
using Point = OpenCvSharp.Point;
using Size = OpenCvSharp.Size;

namespace YMH219_FaceDetection
{
    public class FaceDetectorService : IDisposable
    {
        private readonly CascadeClassifier _faceCascade;

        public FaceDetectorService(string cascadeFileName = "haarcascade_frontalface_default.xml")
        {
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, cascadeFileName);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"Haar Cascade model dosyası bulunamadı: {fullPath}");

            _faceCascade = new CascadeClassifier(fullPath);
            if (_faceCascade.Empty())
                throw new InvalidOperationException("Haar Cascade sınıflandırıcısı yüklenemedi.");
        }

        public (Mat ProcessedFrame, int FaceCount) DetectAndDraw(Mat sourceFrame)
        {
            if (sourceFrame.Empty())
                throw new ArgumentException("İşlenecek görüntü karesi boş.");

            Mat outputFrame = sourceFrame.Clone();
            using Mat grayFrame = new();

            Cv2.CvtColor(outputFrame, grayFrame, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(grayFrame, grayFrame);

            Rect[] faces = _faceCascade.DetectMultiScale(
                image: grayFrame,
                scaleFactor: 1.1,
                minNeighbors: 5,
                flags: HaarDetectionTypes.ScaleImage,
                minSize: new Size(40, 40)
            );

            for (int i = 0; i < faces.Length; i++)
            {
                Rect face = faces[i];
                Cv2.Rectangle(outputFrame, face, new Scalar(0, 220, 90), 2);
                Cv2.PutText(
                    img: outputFrame,
                    text: $"Yuz #{i + 1}",
                    org: new Point(face.X, Math.Max(face.Y - 8, 15)),
                    fontFace: HersheyFonts.HersheySimplex,
                    fontScale: 0.65,
                    color: new Scalar(0, 220, 90),
                    thickness: 2
                );
            }

            return (outputFrame, faces.Length);
        }

        public void Dispose()
        {
            _faceCascade.Dispose();
        }
    }
}