using System;
using System.Drawing;
using OpenCvSharp;

namespace YMH219_FaceRecognition.Models
{
    /// <summary>
    /// Algılanan ve tanınan tek bir yüz nesnesini temsil eden model.
    /// </summary>
    public class DetectedFace
    {
        public Rect Bounds { get; set; }
        public string Label { get; set; }
        public double Confidence { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public Bitmap? FaceCrop { get; set; }

        public DetectedFace(Rect bounds, string label, double confidence, Bitmap? crop = null)
        {
            Bounds = bounds;
            Label = label;
            Confidence = confidence;
            Timestamp = DateTime.Now;
            FaceCrop = crop;
        }

        public string GetConfidencePercentage()
        {
            return $"{Confidence:P0}";
        }

        public override string ToString()
        {
            return $"[{Timestamp:HH:mm:ss}] {Label} ({GetConfidencePercentage()}) - Konum: X={Bounds.X}, Y={Bounds.Y}, W={Bounds.Width}, H={Bounds.Height}";
        }
    }
}
