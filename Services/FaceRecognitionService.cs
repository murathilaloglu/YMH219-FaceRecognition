using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;
using OpenCvSharp.Face;

namespace YMH219_FaceRecognition.Services
{
    /// <summary>
    /// Algılanan yüzleri kullanıcı tarafından eklenen yerel örneklerle LBPH kullanarak karşılaştırır.
    /// </summary>
    public sealed class FaceRecognitionService : IDisposable
    {
        private const int FaceWidth = 100;
        private const int FaceHeight = 100;
        private const double UnknownDistance = 75.0;
        private readonly LBPHFaceRecognizer _recognizer;
        private readonly Dictionary<int, string> _labels = new();
        private int _nextLabel;
        private bool _isTrained;

        public IReadOnlyList<string> KnownClasses => new List<string>(_labels.Values).AsReadOnly();

        public FaceRecognitionService(string? samplesDirectory = null)
        {
            _recognizer = LBPHFaceRecognizer.Create(1, 8, 8, 8, UnknownDistance);
            LoadSamples(samplesDirectory ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FaceSamples"));
        }

        public (string Label, double Confidence) RecognizeFace(Mat faceCrop)
        {
            if (faceCrop == null || faceCrop.Empty()) return ("Bilinmeyen", 0.0);
            if (!_isTrained) return ("Örnek eklenmedi", 0.0);

            using var normalized = NormalizeFace(faceCrop);
            _recognizer.Predict(normalized, out int label, out double distance);
            if (label < 0 || distance > UnknownDistance || !_labels.TryGetValue(label, out string? name))
                return ("Bilinmeyen", DistanceToConfidence(distance));
            return (name, DistanceToConfidence(distance));
        }

        public string AddSample(Mat faceCrop, string personName)
        {
            if (faceCrop == null || faceCrop.Empty())
                throw new ArgumentException("Yüz görüntüsü boş olamaz.", nameof(faceCrop));
            if (string.IsNullOrWhiteSpace(personName))
                throw new ArgumentException("Örnek için bir etiket girilmelidir.", nameof(personName));

            string name = personName.Trim();
            int label = GetOrCreateLabel(name);
            using var normalized = NormalizeFace(faceCrop);
            if (!_isTrained) _recognizer.Train(new[] { normalized }, new[] { label });
            else _recognizer.Update(new[] { normalized }, new[] { label });
            _isTrained = true;

            string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FaceSamples");
            Directory.CreateDirectory(directory);
            string samplePath = Path.Combine(directory, $"{label}_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
            Cv2.ImWrite(samplePath, normalized);
            SaveLabelMap(directory);
            return samplePath;
        }

        public string SaveDetectedFaces(IReadOnlyList<YMH219_FaceRecognition.Models.DetectedFace> faces) =>
            FaceStorageService.SaveFacesToDirectory(faces);

        private void LoadSamples(string directory)
        {
            string labelPath = Path.Combine(directory, "labels.csv");
            if (!File.Exists(labelPath)) return;

            foreach (string line in File.ReadAllLines(labelPath))
            {
                string[] parts = line.Split(',', 2);
                if (parts.Length == 2 && int.TryParse(parts[0], out int id) && !string.IsNullOrWhiteSpace(parts[1]))
                {
                    _labels[id] = parts[1];
                    _nextLabel = Math.Max(_nextLabel, id + 1);
                }
            }

            var images = new List<Mat>();
            var ids = new List<int>();
            try
            {
                foreach (string path in Directory.EnumerateFiles(directory, "*.png"))
                {
                    string file = Path.GetFileNameWithoutExtension(path);
                    int separator = file.IndexOf('_');
                    if (separator <= 0 || !int.TryParse(file[..separator], out int id) || !_labels.ContainsKey(id)) continue;

                    var image = Cv2.ImRead(path, ImreadModes.Grayscale);
                    if (image.Empty()) { image.Dispose(); continue; }
                    images.Add(image);
                    ids.Add(id);
                }

                if (images.Count > 0)
                {
                    _recognizer.Train(images, ids);
                    _isTrained = true;
                }
            }
            finally { foreach (var image in images) image.Dispose(); }
        }

        private int GetOrCreateLabel(string name)
        {
            foreach (var pair in _labels)
                if (string.Equals(pair.Value, name, StringComparison.CurrentCultureIgnoreCase)) return pair.Key;
            int id = _nextLabel++;
            _labels[id] = name;
            return id;
        }

        private void SaveLabelMap(string directory) =>
            File.WriteAllLines(Path.Combine(directory, "labels.csv"), _labels.Select(pair => $"{pair.Key},{pair.Value}"));

        private static Mat NormalizeFace(Mat faceCrop)
        {
            using var gray = new Mat();
            if (faceCrop.Channels() > 1) Cv2.CvtColor(faceCrop, gray, ColorConversionCodes.BGR2GRAY);
            else faceCrop.CopyTo(gray);
            var resized = new Mat();
            Cv2.Resize(gray, resized, new OpenCvSharp.Size(FaceWidth, FaceHeight));
            Cv2.EqualizeHist(resized, resized);
            return resized;
        }

        private static double DistanceToConfidence(double distance) =>
            double.IsFinite(distance) ? Math.Clamp(1.0 - distance / 150.0, 0.0, 1.0) : 0.0;

        public void Dispose() => _recognizer.Dispose();
    }
}
