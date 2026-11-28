using System;
using System.Collections.Generic;
using System.IO;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using YMH219_FaceRecognition.Models;

namespace YMH219_FaceRecognition.Services
{
    /// <summary>
    /// Haar Cascade kullanarak görüntüdeki yüzleri tespit eden
    /// ve tanıma servisiyle birlikte etiketleyip işaretleyen servis.
    /// </summary>
    public class FaceDetectionService : IDisposable
    {
        private CascadeClassifier? _cascade;
        private readonly FaceRecognitionService _recognizer;
        private readonly string _cascadePath;

        public bool IsModelLoaded => _cascade != null && !_cascade.Empty();
        public IReadOnlyList<string> KnownClasses => _recognizer.KnownClasses;

        public string AddTrainingSample(Mat faceCrop, string personName) => _recognizer.AddSample(faceCrop, personName);
        public string SaveDetectedFaces(IReadOnlyList<DetectedFace> faces) => _recognizer.SaveDetectedFaces(faces);

        public FaceDetectionService(string? customCascadePath = null, FaceRecognitionService? recognizer = null)
        {
            _recognizer = recognizer ?? new FaceRecognitionService();

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _cascadePath = customCascadePath ?? Path.Combine(baseDir, "Assets", "haarcascade_frontalface_default.xml");

            // Eğer output Assets içinde değilse alternatif yolları kontrol et
            if (!File.Exists(_cascadePath))
            {
                string altPath = Path.Combine(baseDir, "haarcascade_frontalface_default.xml");
                if (File.Exists(altPath)) _cascadePath = altPath;
            }

            LoadModel();
        }

        private void LoadModel()
        {
            if (File.Exists(_cascadePath))
            {
                try
                {
                    _cascade = new CascadeClassifier(_cascadePath);
                }
                catch
                {
                    _cascade = null;
                }
            }
        }

        public List<DetectedFace> ProcessFrame(Mat frame)
        {
            var results = new List<DetectedFace>();
            if (frame.Empty()) return results;

            if (_cascade == null || _cascade.Empty())
            {
                throw new FileNotFoundException($"Haar Cascade model dosyası bulunamadı:\n{_cascadePath}");
            }

            using var gray = new Mat();
            Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gray, gray);

            // Yüz tespiti
            Rect[] faces = _cascade.DetectMultiScale(
                gray,
                scaleFactor: 1.1,
                minNeighbors: 4,
                flags: HaarDetectionTypes.ScaleImage,
                minSize: new OpenCvSharp.Size(40, 40));

            foreach (var rect in faces)
            {
                // Yüz bölgesini kırp
                using var faceMat = new Mat(frame, rect);
                var (label, confidence) = _recognizer.RecognizeFace(faceMat);

                var cropBmp = BitmapConverter.ToBitmap(faceMat);
                var detectedFace = new DetectedFace(rect, label, confidence, cropBmp);
                results.Add(detectedFace);

                // Çerçeve ve Etiket Çizimi (Görsel İşaretleme)
                DrawFaceOverlay(frame, rect, label, confidence);
            }

            return results;
        }

        private void DrawFaceOverlay(Mat frame, Rect rect, string label, double confidence)
        {
            // 1. Yüz Dikdörtgeni (Canlı Yeşil)
            Scalar boxColor = new Scalar(0, 220, 0); // BGR
            Cv2.Rectangle(frame, rect, boxColor, thickness: 2);

            // 2. Etiket Başlık Arka Planı (Koyu Zemin)
            string text = $"{label} ({confidence:P0})";
            int baseLine = 0;
            OpenCvSharp.Size textSize = Cv2.GetTextSize(text, HersheyFonts.HersheySimplex, 0.55, 1, out baseLine);

            int tagY = Math.Max(0, rect.Y - textSize.Height - 10);
            Rect tagRect = new Rect(rect.X, tagY, Math.Max(rect.Width, textSize.Width + 10), textSize.Height + 10);

            Cv2.Rectangle(frame, tagRect, new Scalar(33, 43, 54), thickness: -1); // Dolu zemin
            Cv2.Rectangle(frame, tagRect, boxColor, thickness: 1);

            // 3. Etiket Metni (Beyaz)
            Cv2.PutText(frame, text, new OpenCvSharp.Point(rect.X + 5, tagY + textSize.Height + 4), HersheyFonts.HersheySimplex, 0.55, new Scalar(255, 255, 255), 1, LineTypes.AntiAlias);
        }

        public void Dispose()
        {
            _cascade?.Dispose();
            // The recognizer is owned and disposed by this service instance.
            _recognizer.Dispose();
        }
    }
}
