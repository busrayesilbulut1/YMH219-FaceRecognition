using Font = System.Drawing.Font;
using Button = System.Windows.Forms.Button;
using Label = System.Windows.Forms.Label;

using System.Windows.Controls;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace YMH219_FaceDetection
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            picDisplay = new PictureBox();
            btnStartCamera = new Button();
            btnStopCamera = new Button();
            btnLoadImage = new Button();
            btnSaveImage = new Button();
            btnClear = new Button();
            lblFaceCount = new Label();
            lblStatus = new Label();
            frameTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picDisplay).BeginInit();
            SuspendLayout();

            // picDisplay
            picDisplay.BackColor = Color.FromArgb(24, 24, 28);
            picDisplay.BorderStyle = BorderStyle.FixedSingle;
            picDisplay.Location = new Point(16, 16);
            picDisplay.Name = "picDisplay";
            picDisplay.Size = new Size(760, 450);
            picDisplay.SizeMode = PictureBoxSizeMode.Zoom;
            picDisplay.TabIndex = 0;
            picDisplay.TabStop = false;

            // btnStartCamera
            btnStartCamera.Location = new Point(16, 482);
            btnStartCamera.Name = "btnStartCamera";
            btnStartCamera.Size = new Size(135, 36);
            btnStartCamera.TabIndex = 1;
            btnStartCamera.Text = "Kamerayı Başlat";
            btnStartCamera.UseVisualStyleBackColor = true;
            btnStartCamera.Click += btnStartCamera_Click;

            // btnStopCamera
            btnStopCamera.Enabled = false;
            btnStopCamera.Location = new Point(159, 482);
            btnStopCamera.Name = "btnStopCamera";
            btnStopCamera.Size = new Size(135, 36);
            btnStopCamera.TabIndex = 2;
            btnStopCamera.Text = "Kamerayı Durdur";
            btnStopCamera.UseVisualStyleBackColor = true;
            btnStopCamera.Click += btnStopCamera_Click;

            // btnLoadImage
            btnLoadImage.Location = new Point(302, 482);
            btnLoadImage.Name = "btnLoadImage";
            btnLoadImage.Size = new Size(145, 36);
            btnLoadImage.TabIndex = 3;
            btnLoadImage.Text = "Fotoğraftan Yüz Bul";
            btnLoadImage.UseVisualStyleBackColor = true;
            btnLoadImage.Click += btnLoadImage_Click;

            // btnSaveImage
            btnSaveImage.Enabled = false;
            btnSaveImage.Location = new Point(455, 482);
            btnSaveImage.Name = "btnSaveImage";
            btnSaveImage.Size = new Size(135, 36);
            btnSaveImage.TabIndex = 4;
            btnSaveImage.Text = "Görüntüyü Kaydet";
            btnSaveImage.UseVisualStyleBackColor = true;
            btnSaveImage.Click += btnSaveImage_Click;

            // btnClear
            btnClear.Location = new Point(598, 482);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(90, 36);
            btnClear.TabIndex = 5;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;

            // lblFaceCount
            lblFaceCount.AutoSize = true;
            lblFaceCount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFaceCount.ForeColor = Color.DarkGreen;
            lblFaceCount.Location = new Point(696, 489);
            lblFaceCount.Name = "lblFaceCount";
            lblFaceCount.Size = new Size(76, 20);
            lblFaceCount.TabIndex = 6;
            lblFaceCount.Text = "Yüz: 0";

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblStatus.Location = new Point(16, 530);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(78, 15);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Durum: Hazır";

            // frameTimer
            frameTimer.Interval = 33;
            frameTimer.Tick += frameTimer_Tick;

            // MainForm
            ClientSize = new Size(792, 558);
            Controls.Add(picDisplay);
            Controls.Add(btnStartCamera);
            Controls.Add(btnStopCamera);
            Controls.Add(btnLoadImage);
            Controls.Add(btnSaveImage);
            Controls.Add(btnClear);
            Controls.Add(lblFaceCount);
            Controls.Add(lblStatus);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Yüz Tespiti (Face Detection)";
            FormClosing += MainForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)picDisplay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private PictureBox picDisplay;
        private Button btnStartCamera;
        private Button btnStopCamera;
        private Button btnLoadImage;
        private Button btnSaveImage;
        private Button btnClear;
        private Label lblFaceCount;
        private Label lblStatus;
        private System.Windows.Forms.Timer frameTimer;
    }
}

