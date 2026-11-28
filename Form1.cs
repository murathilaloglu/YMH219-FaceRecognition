using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using YMH219_FaceRecognition.Models;
using YMH219_FaceRecognition.Services;

namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
        private readonly CameraService _camera;
        private readonly FaceDetectionService _detector;
        private readonly List<DetectedFace> _lastDetectedFaces = new List<DetectedFace>();

        public Form1()
        {
            InitializeComponent();

            _camera = new CameraService();
            _camera.OnFrameCaptured += Camera_OnFrameCaptured;
            _camera.OnError += Camera_OnError;
            _camera.OnStateChanged += Camera_OnStateChanged;
            try
            {
                _detector = new FaceDetectionService();
                if (!_detector.IsModelLoaded)
                {
                    statusText.Text = "Uyarı: Haar Cascade modeli henüz yüklenemedi.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Yüz algılama modeli yüklenirken hata oluştu:\n{ex.Message}",
                    "Model Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                _detector = new FaceDetectionService();
            }
        }

        private void BtnStartCamera_Click(object? sender, EventArgs e)
        {
            _camera.Start(0);
        }

        private void BtnStopCamera_Click(object? sender, EventArgs e)
        {
            _camera.Stop();
        }

        private void BtnLoadImage_Click(object? sender, EventArgs e)
        {
            _camera.Stop();

            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar (*.*)|*.*";
                ofd.Title = "Yüz Tespiti İçin Resim Dosyası Seç";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using var mat = Cv2.ImRead(ofd.FileName, ImreadModes.Color);
                        if (mat.Empty())
                        {
                            MessageBox.Show("Seçilen resim dosyası okunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        var faces = _detector.ProcessFrame(mat);
                        UpdateDetectedFacesUi(faces);

                        var bmp = BitmapConverter.ToBitmap(mat);
                        var old = pbView.Image;
                        pbView.Image = bmp;
                        old?.Dispose();

                        statusText.Text = $"Resim analiz edildi: {Path.GetFileName(ofd.FileName)} | {faces.Count} yüz bulundu.";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Resim işleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnSaveFaces_Click(object? sender, EventArgs e)
        {
            if (_lastDetectedFaces.Count == 0)
            {
                MessageBox.Show("Kaydedilecek algılanmış yüz bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using var prompt = new Form
                {
                    Text = "Yüz Örneği Ekle",
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    StartPosition = FormStartPosition.CenterParent,
                    ClientSize = new System.Drawing.Size(340, 112),
                    MinimizeBox = false,
                    MaximizeBox = false
                };
                var message = new Label { Text = "Seçili yüz için gönüllü/yerel etiket:", Left = 12, Top = 12, Width = 310 };
                var nameInput = new TextBox { Left = 12, Top = 36, Width = 310 };
                var addButton = new Button { Text = "Örneği Ekle", Left = 222, Top = 72, Width = 100, DialogResult = DialogResult.OK };
                prompt.Controls.AddRange(new Control[] { message, nameInput, addButton });
                prompt.AcceptButton = addButton;
                if (prompt.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(nameInput.Text)) return;

                var selectedFaces = lvFaces.SelectedIndices.Cast<int>().ToList();
                if (selectedFaces.Count == 0) selectedFaces.Add(0);
                int added = 0;
                foreach (int index in selectedFaces)
                {
                    if (index < 0 || index >= _lastDetectedFaces.Count || _lastDetectedFaces[index].FaceCrop == null) continue;
                    using var sample = BitmapConverter.ToMat(_lastDetectedFaces[index].FaceCrop!);
                    _detector.AddTrainingSample(sample, nameInput.Text);
                    added++;
                }
                MessageBox.Show($"{added} örnek tanıma kümesine eklendi. Etiket: {nameInput.Text.Trim()}", "Örnek Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Yüzler kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Camera_OnFrameCaptured(Mat frame)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<Mat>(Camera_OnFrameCaptured), frame);
                return;
            }

            try
            {
                var faces = _detector.ProcessFrame(frame);
                UpdateDetectedFacesUi(faces);

                var bmp = BitmapConverter.ToBitmap(frame);
                var old = pbView.Image;
                pbView.Image = bmp;
                old?.Dispose();
            }
            catch (Exception ex)
            {
                statusText.Text = $"İşleme hatası: {ex.Message}";
            }
            finally
            {
                frame.Dispose();
            }
        }

        private void UpdateDetectedFacesUi(List<DetectedFace> faces)
        {
            _lastDetectedFaces.Clear();
            _lastDetectedFaces.AddRange(faces);

            lblFacesTitle.Text = $"👤 Algılanan Yüzler ({faces.Count})";
            statusCount.Text = $"Algılanan Yüz: {faces.Count}";

            lvFaces.Items.Clear();
            foreach (var f in faces)
            {
                var lvi = new ListViewItem(f.Label);
                lvi.SubItems.Add(f.GetConfidencePercentage());
                lvi.SubItems.Add(f.Timestamp.ToString("HH:mm:ss"));

                if (f.Confidence >= 0.90) lvi.ForeColor = Color.DarkGreen;
                else if (f.Confidence >= 0.80) lvi.ForeColor = Color.DarkBlue;
                else lvi.ForeColor = Color.DarkOrange;

                lvFaces.Items.Add(lvi);
            }
        }

        private void Camera_OnStateChanged(bool isRunning)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<bool>(Camera_OnStateChanged), isRunning);
                return;
            }

            btnStartCamera.Enabled = !isRunning;
            btnStopCamera.Enabled = isRunning;

            if (isRunning)
            {
                lblStatusBadge.Text = "● KAMERA AKTİF";
                lblStatusBadge.BackColor = Color.FromArgb(40, 167, 69);
                statusText.Text = "Kamera akışı aktif. Yüzler tespit edilip etiketleniyor...";
            }
            else
            {
                lblStatusBadge.Text = "■ KAMERA KAPALI";
                lblStatusBadge.BackColor = Color.FromArgb(220, 53, 69);
                statusText.Text = "Kamera durduruldu.";
            }
        }

        private void Camera_OnError(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(Camera_OnError), message);
                return;
            }

            MessageBox.Show(message, "Kamera Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            statusText.Text = message;
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _camera.Dispose();
            _detector.Dispose();
        }
    }
}
