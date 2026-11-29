using OpenCvSharp;

namespace YMH219_FaceDetection
{
    public class CameraCaptureService : IDisposable
    {
        private VideoCapture? _capture;

        public bool IsRunning => _capture != null && _capture.IsOpened();

        public void Start(int cameraIndex = 0)
        {
            Stop();
            _capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);
            if (!_capture.IsOpened())
            {
                _capture.Dispose();
                _capture = null;
                throw new InvalidOperationException("Kamera açılamadı. Başka bir uygulama kamerayı kullanıyor olabilir veya sistemde kamera bağlı değil.");
            }
        }

        public Mat? ReadFrame()
        {
            if (!IsRunning || _capture == null) return null;

            Mat frame = new();
            if (!_capture.Read(frame) || frame.Empty())
            {
                frame.Dispose();
                return null;
            }

            return frame;
        }

        public void Stop()
        {
            if (_capture != null)
            {
                _capture.Release();
                _capture.Dispose();
                _capture = null;
            }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}