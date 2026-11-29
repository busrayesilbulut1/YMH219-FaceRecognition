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
            grpRecognition = new GroupBox();
            lblLabel = new Label();
            txtLabel = new TextBox();
            btnAddSample = new Button();
            btnTrain = new Button();
            btnDeleteSamples = new Button();
            lblSamples = new Label();
            lblPrediction = new Label();
            lblStatus = new Label();
            frameTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picDisplay).BeginInit();
            grpRecognition.SuspendLayout();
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
            btnStartCamera.Location = new Point(16, 478);
            btnStartCamera.Name = "btnStartCamera";
            btnStartCamera.Size = new Size(135, 36);
            btnStartCamera.TabIndex = 1;
            btnStartCamera.Text = "Kamerayı Başlat";
            btnStartCamera.UseVisualStyleBackColor = true;
            btnStartCamera.Click += btnStartCamera_Click;

            // btnStopCamera
            btnStopCamera.Enabled = false;
            btnStopCamera.Location = new Point(157, 478);
            btnStopCamera.Name = "btnStopCamera";
            btnStopCamera.Size = new Size(135, 36);
            btnStopCamera.TabIndex = 2;
            btnStopCamera.Text = "Kamerayı Durdur";
            btnStopCamera.UseVisualStyleBackColor = true;
            btnStopCamera.Click += btnStopCamera_Click;

            // btnLoadImage
            btnLoadImage.Location = new Point(298, 478);
            btnLoadImage.Name = "btnLoadImage";
            btnLoadImage.Size = new Size(120, 36);
            btnLoadImage.TabIndex = 3;
            btnLoadImage.Text = "Görüntü Seç";
            btnLoadImage.UseVisualStyleBackColor = true;
            btnLoadImage.Click += btnLoadImage_Click;

            // btnSaveImage
            btnSaveImage.Enabled = false;
            btnSaveImage.Location = new Point(424, 478);
            btnSaveImage.Name = "btnSaveImage";
            btnSaveImage.Size = new Size(140, 36);
            btnSaveImage.TabIndex = 4;
            btnSaveImage.Text = "Görüntüyü Kaydet";
            btnSaveImage.UseVisualStyleBackColor = true;
            btnSaveImage.Click += btnSaveImage_Click;

            // btnClear
            btnClear.Location = new Point(570, 478);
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
            lblFaceCount.Location = new Point(676, 485);
            lblFaceCount.Name = "lblFaceCount";
            lblFaceCount.TabIndex = 6;
            lblFaceCount.Text = "Yüz: 0";

            // grpRecognition
            grpRecognition.Controls.Add(lblLabel);
            grpRecognition.Controls.Add(txtLabel);
            grpRecognition.Controls.Add(btnAddSample);
            grpRecognition.Controls.Add(btnTrain);
            grpRecognition.Controls.Add(btnDeleteSamples);
            grpRecognition.Controls.Add(lblSamples);
            grpRecognition.Location = new Point(16, 524);
            grpRecognition.Name = "grpRecognition";
            grpRecognition.Size = new Size(760, 92);
            grpRecognition.TabIndex = 7;
            grpRecognition.TabStop = false;
            grpRecognition.Text = "Yüz Tanıma (yalnızca gönüllü / kendi örnekleriniz)";

            // lblLabel
            lblLabel.AutoSize = true;
            lblLabel.Location = new Point(12, 30);
            lblLabel.Name = "lblLabel";
            lblLabel.Text = "Etiket (Ad):";

            // txtLabel
            txtLabel.Location = new Point(95, 26);
            txtLabel.MaxLength = 40;
            txtLabel.Name = "txtLabel";
            txtLabel.Size = new Size(170, 23);
            txtLabel.TabIndex = 0;

            // btnAddSample
            btnAddSample.Location = new Point(278, 21);
            btnAddSample.Name = "btnAddSample";
            btnAddSample.Size = new Size(130, 32);
            btnAddSample.TabIndex = 1;
            btnAddSample.Text = "Örnek Ekle";
            btnAddSample.UseVisualStyleBackColor = true;
            btnAddSample.Click += btnAddSample_Click;

            // btnTrain
            btnTrain.Location = new Point(416, 21);
            btnTrain.Name = "btnTrain";
            btnTrain.Size = new Size(130, 32);
            btnTrain.TabIndex = 2;
            btnTrain.Text = "Modeli Eğit";
            btnTrain.UseVisualStyleBackColor = true;
            btnTrain.Click += btnTrain_Click;

            // btnDeleteSamples
            btnDeleteSamples.Location = new Point(554, 21);
            btnDeleteSamples.Name = "btnDeleteSamples";
            btnDeleteSamples.Size = new Size(130, 32);
            btnDeleteSamples.TabIndex = 3;
            btnDeleteSamples.Text = "Örnekleri Sil";
            btnDeleteSamples.UseVisualStyleBackColor = true;
            btnDeleteSamples.Click += btnDeleteSamples_Click;

            // lblSamples
            lblSamples.AutoSize = true;
            lblSamples.ForeColor = Color.DimGray;
            lblSamples.Location = new Point(12, 64);
            lblSamples.Name = "lblSamples";
            lblSamples.Text = "Kayıtlı örnek yok   |   Model: eğitilmedi";

            // lblPrediction
            lblPrediction.AutoSize = true;
            lblPrediction.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPrediction.ForeColor = Color.FromArgb(21, 101, 192);
            lblPrediction.Location = new Point(16, 626);
            lblPrediction.Name = "lblPrediction";
            lblPrediction.Text = "Tahmin: —";

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblStatus.Location = new Point(16, 652);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Durum: Hazır";

            // frameTimer
            frameTimer.Interval = 33;
            frameTimer.Tick += frameTimer_Tick;

            // MainForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(792, 680);
            Controls.Add(picDisplay);
            Controls.Add(btnStartCamera);
            Controls.Add(btnStopCamera);
            Controls.Add(btnLoadImage);
            Controls.Add(btnSaveImage);
            Controls.Add(btnClear);
            Controls.Add(lblFaceCount);
            Controls.Add(grpRecognition);
            Controls.Add(lblPrediction);
            Controls.Add(lblStatus);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Yüz Algılama ve Tanıma";
            FormClosing += MainForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)picDisplay).EndInit();
            grpRecognition.ResumeLayout(false);
            grpRecognition.PerformLayout();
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
        private GroupBox grpRecognition;
        private Label lblLabel;
        private TextBox txtLabel;
        private Button btnAddSample;
        private Button btnTrain;
        private Button btnDeleteSamples;
        private Label lblSamples;
        private Label lblPrediction;
        private Label lblStatus;
        private System.Windows.Forms.Timer frameTimer;
    }
}
