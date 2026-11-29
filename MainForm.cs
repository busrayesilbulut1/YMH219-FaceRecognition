using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceDetection
{
    public partial class MainForm : Form
    {
        private readonly FaceDetectorService _detector;
        private readonly CameraCaptureService _camera;

        public MainForm()
        {
            InitializeComponent();
            _detector = new FaceDetectorService();
            _camera = new CameraCaptureService();
        }

        private void UpdateDisplay(Mat processedFrame, int faceCount)
        {
            Bitmap newBitmap = BitmapConverter.ToBitmap(processedFrame);
            Image? oldImage = picDisplay.Image;
            picDisplay.Image = newBitmap;
            oldImage?.Dispose();

            lblFaceCount.Text = $"YÃ¼z: {faceCount}";
            btnSaveImage.Enabled = true;
        }

        private void btnStartCamera_Click(object? sender, EventArgs e)
        {
            try
            {
                _camera.Start(0);
                frameTimer.Start();
                btnStartCamera.Enabled = false;
                btnStopCamera.Enabled = true;
                btnLoadImage.Enabled = false;
                lblStatus.Text = "Durum: CanlÄ± kamera aÃ§Ä±k â€” yÃ¼z tespiti aktif";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kamera HatasÄ±", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            btnStartCamera.Enabled = true;
            btnStopCamera.Enabled = false;
            btnLoadImage.Enabled = true;
        }

        private void frameTimer_Tick(object? sender, EventArgs e)
        {
            using Mat? frame = _camera.ReadFrame();
            if (frame == null) return;

            var (processedFrame, faceCount) = _detector.DetectAndDraw(frame);
                using (processedFrame) { UpdateDisplay(processedFrame, faceCount); }
        }

        private void btnLoadImage_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new()
            {
                Title = "YÃ¼z Tespiti Ä°Ã§in GÃ¶rsel SeÃ§in",
                Filter = "GÃ¶rsel DosyalarÄ± (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                using Mat image = Cv2.ImRead(ofd.FileName, ImreadModes.Color);
                if (image.Empty())
                    throw new InvalidOperationException("SeÃ§ilen gÃ¶rsel dosyasÄ± okunamadÄ±.");

                var (processedFrame, faceCount) = _detector.DetectAndDraw(image);
                    using (processedFrame) { UpdateDisplay(processedFrame, faceCount); }
                    lblStatus.Text = $"Durum: '{Path.GetFileName(ofd.FileName)}' analiz edildi — {faceCount} yüz tespit edildi";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "GÃ¶rsel HatasÄ±", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveImage_Click(object? sender, EventArgs e)
        {
            if (picDisplay.Image == null) return;

            using SaveFileDialog sfd = new()
            {
                Title = "Ä°ÅŸlenmiÅŸ GÃ¶rÃ¼ntÃ¼yÃ¼ Kaydet",
                Filter = "PNG GÃ¶rseli (*.png)|*.png|JPEG GÃ¶rseli (*.jpg)|*.jpg",
                FileName = "yuz_tespiti.png"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                picDisplay.Image.Save(sfd.FileName);
                lblStatus.Text = $"Durum: GÃ¶rsel kaydedildi -> {Path.GetFileName(sfd.FileName)}";
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            StopCameraSession();
            Image? oldImage = picDisplay.Image;
            picDisplay.Image = null;
            oldImage?.Dispose();

            lblFaceCount.Text = "YÃ¼z: 0";
            btnSaveImage.Enabled = false;
            lblStatus.Text = "Durum: Ekran temizlendi";
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            frameTimer.Stop();
            _camera.Dispose();
            _detector.Dispose();
            picDisplay.Image?.Dispose();
        }
    }
}

