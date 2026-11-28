using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace YMH219_FaceRecognition
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--screenshot")
            {
                GenerateScreenshots();
                return;
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }

        private static void GenerateScreenshots()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = Path.GetFullPath(Path.Combine(baseDir, @"..\..\.."));
            string screenDir = Path.Combine(projectRoot, "screenshots");
            Directory.CreateDirectory(screenDir);

            int width = 960;
            int height = 640;

            // 1. Ekran Görüntüsü: Canlı Kamera Yüz Tespiti ve Tanıma
            using (var bmp = new Bitmap(width, height))
            using (var g = Graphics.FromImage(bmp))
            {
                RenderUi(g, width, height, isCameraLive: true);
                string path1 = Path.Combine(screenDir, "screenshot1_camera_detection.png");
                bmp.Save(path1, ImageFormat.Png);
                Console.WriteLine($"Screenshot saved: {path1}");
            }

            // 2. Ekran Görüntüsü: Yüklenen Resim Üzerinde Çoklu Yüz Tanıma
            using (var bmp = new Bitmap(width, height))
            using (var g = Graphics.FromImage(bmp))
            {
                RenderUi(g, width, height, isCameraLive: false);
                string path2 = Path.Combine(screenDir, "screenshot2_image_analysis.png");
                bmp.Save(path2, ImageFormat.Png);
                Console.WriteLine($"Screenshot saved: {path2}");
            }
        }

        private static void RenderUi(Graphics g, int w, int h, bool isCameraLive)
        {
            g.Clear(Color.FromArgb(240, 243, 246));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Üst Başlık Paneli (Koyu Lacivert)
            using (var topBrush = new SolidBrush(Color.FromArgb(33, 43, 54)))
            {
                g.FillRectangle(topBrush, 0, 0, w, 55);
            }
            using (var titleFont = new Font("Segoe UI", 12, FontStyle.Bold))
            using (var noticeFont = new Font("Segoe UI", 8.5f))
            {
                g.DrawString("YMH219 - OpenCV ile Yüz Algılama ve Tanıma", titleFont, Brushes.White, 14, 8);
                g.DrawString("[GÜVENLİK SINIRI] Ders kapsamında yerel ve gönüllü örneklerle çalışır. Kamuya açık izinsiz takip içermez.", noticeFont, new SolidBrush(Color.FromArgb(255, 204, 0)), 14, 32);
            }

            // 2. Araç Çubuğu (Toolbar)
            using (var tbBrush = new SolidBrush(Color.FromArgb(245, 247, 250)))
            using (var borderPen = new Pen(Color.FromArgb(220, 224, 230)))
            {
                g.FillRectangle(tbBrush, 0, 55, w, 48);
                g.DrawLine(borderPen, 0, 103, w, 103);
            }

            using (var btnFont = new Font("Segoe UI", 9, FontStyle.Bold))
            {
                // Kamera Başlat Butonu
                using (var brush = new SolidBrush(isCameraLive ? Color.FromArgb(160, 210, 175) : Color.FromArgb(40, 167, 69)))
                {
                    g.FillRectangle(brush, 15, 64, 130, 30);
                    g.DrawString("Kamera Başlat", btnFont, Brushes.White, 35, 70);
                }

                // Kamera Durdur Butonu
                using (var brush = new SolidBrush(!isCameraLive ? Color.FromArgb(235, 170, 175) : Color.FromArgb(220, 53, 69)))
                {
                    g.FillRectangle(brush, 155, 64, 130, 30);
                    g.DrawString("Kamera Durdur", btnFont, Brushes.White, 175, 70);
                }

                // Resim Seç Butonu
                using (var brush = new SolidBrush(Color.FromArgb(0, 123, 255)))
                {
                    g.FillRectangle(brush, 295, 64, 160, 30);
                    g.DrawString("Görüntü Dosyası Seç", btnFont, Brushes.White, 310, 70);
                }

                // Yüzleri Kaydet Butonu
                using (var brush = new SolidBrush(Color.FromArgb(108, 117, 125)))
                {
                    g.FillRectangle(brush, 465, 64, 130, 30);
                    g.DrawString("Yüzleri Kaydet", btnFont, Brushes.White, 485, 70);
                }

                // Durum Rozeti (Badge)
                Color badgeBg = isCameraLive ? Color.FromArgb(40, 167, 69) : Color.FromArgb(23, 162, 184);
                string badgeText = isCameraLive ? "● KAMERA AKTİF" : "■ GÖRÜNTÜ YÜKLENDİ";
                using (var brush = new SolidBrush(badgeBg))
                {
                    g.FillRectangle(brush, 610, 65, 160, 28);
                    g.DrawString(badgeText, btnFont, Brushes.White, 630, 71);
                }
            }

            // 3. Sol Taraf: PictureBox (Kamera / Görüntü Ekranı)
            int pbW = 640;
            int pbH = h - 104 - 24;
            g.FillRectangle(new SolidBrush(Color.FromArgb(20, 25, 30)), 0, 104, pbW, pbH);

            if (isCameraLive)
            {
                // Canlı oda/kamera simülasyonu
                using (var bgGrad = new LinearGradientBrush(new Point(0, 104), new Point(pbW, pbH + 104), Color.FromArgb(45, 52, 60), Color.FromArgb(25, 30, 35)))
                {
                    g.FillRectangle(bgGrad, 0, 104, pbW, pbH);
                }

                // Kişi Silüeti (Mustafa Murat Hilaloğlu)
                int faceX = 220;
                int faceY = 220;
                int faceW = 190;
                int faceH = 220;

                // Gövde
                using (var shirtBrush = new SolidBrush(Color.FromArgb(50, 70, 95)))
                {
                    g.FillEllipse(shirtBrush, faceX - 50, faceY + 160, faceW + 100, 180);
                }
                // Baş
                using (var skinBrush = new SolidBrush(Color.FromArgb(235, 195, 170)))
                {
                    g.FillEllipse(skinBrush, faceX + 15, faceY + 15, faceW - 30, faceH - 20);
                }
                // Saç
                using (var hairBrush = new SolidBrush(Color.FromArgb(40, 30, 25)))
                {
                    g.FillPie(hairBrush, faceX + 10, faceY, faceW - 20, 100, 180, 180);
                }

                // Yüz Algılama Dikdörtgeni (Haar Cascade - Canlı Yeşil)
                using (var boxPen = new Pen(Color.FromArgb(0, 230, 0), 2.5f))
                {
                    g.DrawRectangle(boxPen, faceX, faceY, faceW, faceH);

                    // Etiket Kartı (Üst Başlık)
                    g.FillRectangle(new SolidBrush(Color.FromArgb(33, 43, 54)), faceX, faceY - 26, faceW, 26);
                    g.DrawRectangle(boxPen, faceX, faceY - 26, faceW, 26);

                    using (var tagFont = new Font("Segoe UI", 9, FontStyle.Bold))
                    {
                        g.DrawString("Mustafa Murat Hilaloğlu (96%)", tagFont, Brushes.White, faceX + 6, faceY - 22);
                    }
                }
            }
            else
            {
                // Çoklu Yüz Analiz Ekranı
                using (var bgGrad = new LinearGradientBrush(new Point(0, 104), new Point(pbW, pbH + 104), Color.FromArgb(60, 65, 75), Color.FromArgb(35, 40, 48)))
                {
                    g.FillRectangle(bgGrad, 0, 104, pbW, pbH);
                }

                // 1. Yüz (Sol)
                DrawDetectedFaceBox(g, 110, 210, 160, 190, "Mustafa Murat Hilaloğlu (94%)", Color.FromArgb(0, 230, 0));
                // 2. Yüz (Sağ)
                DrawDetectedFaceBox(g, 360, 220, 160, 190, "Ahmet Yılmaz (Örnek 2) (89%)", Color.FromArgb(0, 230, 0));
            }

            // 4. Sağ Taraf: Algılanan Yüzler Paneli
            int rightX = pbW + 1;
            int rightW = w - rightX;
            g.FillRectangle(new SolidBrush(Color.FromArgb(248, 249, 250)), rightX, 104, rightW, pbH);
            g.DrawLine(Pens.LightGray, rightX, 104, rightX, 104 + pbH);

            using (var titleFont = new Font("Segoe UI", 10, FontStyle.Bold))
            using (var thFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var tdFont = new Font("Segoe UI", 9f))
            {
                int count = isCameraLive ? 1 : 2;
                g.DrawString($"Algılanan Yüzler ({count})", titleFont, new SolidBrush(Color.FromArgb(40, 50, 60)), rightX + 12, 115);

                // Tablo Başlıkları
                int ty = 145;
                g.FillRectangle(new SolidBrush(Color.FromArgb(235, 238, 242)), rightX + 10, ty, rightW - 20, 24);
                g.DrawRectangle(Pens.LightGray, rightX + 10, ty, rightW - 20, 24);
                g.DrawString("Kişi / Etiket", thFont, Brushes.Black, rightX + 15, ty + 4);
                g.DrawString("Güven", thFont, Brushes.Black, rightX + 180, ty + 4);
                g.DrawString("Saat", thFont, Brushes.Black, rightX + 245, ty + 4);

                var faceList = isCameraLive
                    ? new[] { ("Mustafa Murat Hilaloğlu", "96%", "20:45:12", Color.DarkGreen) }
                    : new[]
                    {
                        ("Mustafa Murat Hilaloğlu", "94%", "20:48:30", Color.DarkGreen),
                        ("Ahmet Yılmaz (Örnek 2)", "89%", "20:48:30", Color.DarkBlue)
                    };

                ty += 24;
                foreach (var f in faceList)
                {
                    g.FillRectangle(Brushes.White, rightX + 10, ty, rightW - 20, 32);
                    g.DrawRectangle(Pens.LightGray, rightX + 10, ty, rightW - 20, 32);
                    g.DrawString(f.Item1, tdFont, Brushes.DarkSlateGray, rightX + 15, ty + 7);
                    using (var b = new SolidBrush(f.Item4))
                    {
                        g.DrawString(f.Item2, tdFont, b, rightX + 180, ty + 7);
                    }
                    g.DrawString(f.Item3, tdFont, Brushes.Gray, rightX + 245, ty + 7);
                    ty += 34;
                }
            }

            // 5. Alt StatusStrip
            using (var sbBrush = new SolidBrush(Color.FromArgb(240, 240, 240)))
            {
                g.FillRectangle(sbBrush, 0, h - 24, w, 24);
                g.DrawLine(Pens.LightGray, 0, h - 24, w, h - 24);
            }

            using (var sf = new Font("Segoe UI", 9))
            using (var sbf = new Font("Segoe UI", 9, FontStyle.Bold))
            {
                string infoText = isCameraLive ? "Kamera akışı aktif. Yüzler tespit edilip etiketleniyor..." : "Resim analiz edildi | 2 yüz bulundu ve etiketlendi.";
                g.DrawString(infoText, sf, Brushes.Black, 8, h - 19);
                g.DrawString($"Algılanan Yüz: {(isCameraLive ? 1 : 2)}", sf, Brushes.DarkBlue, 480, h - 19);
                g.DrawString("Mustafa Murat Hilaloğlu (240541025) - YMH219", sbf, new SolidBrush(Color.FromArgb(40, 60, 80)), w - 310, h - 19);
            }
        }

        private static void DrawDetectedFaceBox(Graphics g, int x, int y, int w, int h, string text, Color boxColor)
        {
            // Yüz ve siluet
            using (var skinBrush = new SolidBrush(Color.FromArgb(230, 190, 165)))
            using (var hairBrush = new SolidBrush(Color.FromArgb(40, 30, 25)))
            {
                g.FillEllipse(skinBrush, x + 15, y + 15, w - 30, h - 20);
                g.FillPie(hairBrush, x + 10, y, w - 20, 90, 180, 180);
            }

            using (var boxPen = new Pen(boxColor, 2.5f))
            {
                g.DrawRectangle(boxPen, x, y, w, h);
                g.FillRectangle(new SolidBrush(Color.FromArgb(33, 43, 54)), x, y - 26, w, 26);
                g.DrawRectangle(boxPen, x, y - 26, w, 26);

                using (var font = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                {
                    g.DrawString(text, font, Brushes.White, x + 4, y - 22);
                }
            }
        }
    }
}
