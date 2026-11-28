using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        private void BuildTopPanels()
        {
            topBanner.Dock = DockStyle.Top;
            topBanner.Height = 55;
            topBanner.BackColor = Color.FromArgb(33, 43, 54);

            var lblTitle = new Label
            {
                Text = "YMH219 - OpenCV ile Yüz Algılama ve Tanıma",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(14, 8),
                AutoSize = true
            };

            var lblNotice = new Label
            {
                Text = "🛡️ Güvenlik Sınırı: Ders kapsamında yerel ve gönüllü örneklerle çalışır. Kamuya açık izinsiz takip içermez.",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(255, 204, 0),
                Location = new Point(14, 32),
                AutoSize = true
            };

            topBanner.Controls.AddRange(new Control[] { lblTitle, lblNotice });

            toolbarPanel.Dock = DockStyle.Top;
            toolbarPanel.Height = 48;
            toolbarPanel.BackColor = Color.FromArgb(245, 247, 250);
            toolbarPanel.Padding = new Padding(10, 8, 10, 8);

            btnStartCamera = new Button
            {
                Text = "▶️ Kamera Başlat",
                Location = new Point(15, 9),
                Size = new Size(130, 30),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnStartCamera.Click += BtnStartCamera_Click;

            btnStopCamera = new Button
            {
                Text = "⏹️ Kamera Durdur",
                Location = new Point(155, 9),
                Size = new Size(130, 30),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Enabled = false
            };
            btnStopCamera.Click += BtnStopCamera_Click;

            btnLoadImage = new Button
            {
                Text = "🖼️ Görüntü Dosyası Seç",
                Location = new Point(295, 9),
                Size = new Size(165, 30),
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnLoadImage.Click += BtnLoadImage_Click;

            btnSaveFaces = new Button
            {
                Text = "➕ Yüz Örneği Ekle",
                Location = new Point(465, 9),
                Size = new Size(160, 30),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnSaveFaces.Click += BtnSaveFaces_Click;

            lblStatusBadge = new Label
            {
                Text = "■ KAMERA KAPALI",
                Location = new Point(635, 10),
                Size = new Size(150, 28),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            toolbarPanel.Controls.AddRange(new Control[] { btnStartCamera, btnStopCamera, btnLoadImage, btnSaveFaces, lblStatusBadge });
        }

        private void BuildMainSplit()
        {
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.SplitterDistance = 640;

            // Sol Panel: Canlı Kamera / Görüntüleme
            pbView.Dock = DockStyle.Fill;
            pbView.BackColor = Color.FromArgb(20, 25, 30);
            pbView.SizeMode = PictureBoxSizeMode.Zoom;
            splitContainer.Panel1.Controls.Add(pbView);

            // Sağ Panel: Algılanan Yüzler Tablosu
            var pnlRight = splitContainer.Panel2;
            pnlRight.BackColor = Color.FromArgb(248, 249, 250);
            pnlRight.Padding = new Padding(8);

            lblFacesTitle = new Label
            {
                Text = "👤 Algılanan Yüzler (0)",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 50, 60)
            };

            lvFaces.Dock = DockStyle.Fill;
            lvFaces.View = View.Details;
            lvFaces.FullRowSelect = true;
            lvFaces.GridLines = true;
            lvFaces.Font = new Font("Segoe UI", 9.5f);
            lvFaces.Columns.Add("Kişi / Etiket", 140);
            lvFaces.Columns.Add("Güven", 75);
            lvFaces.Columns.Add("Saat", 75);

            pnlRight.Controls.Add(lvFaces);
            pnlRight.Controls.Add(lblFacesTitle);
        }
    }
}
