using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using YMH219_FaceRecognition.Models;

namespace YMH219_FaceRecognition.Services
{
    /// <summary>
    /// Algılanan yüz kırpmalarını yerel klasöre kaydeden servis.
    /// </summary>
    public static class FaceStorageService
    {
        public static string SaveFacesToDirectory(IReadOnlyList<DetectedFace> faces, string? targetFolder = null)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string folder = targetFolder ?? Path.Combine(baseDir, "DetectedFaces");
            Directory.CreateDirectory(folder);

            int savedCount = 0;
            foreach (var face in faces)
            {
                if (face.FaceCrop != null)
                {
                    string safeLabel = string.Join("_", face.Label.Split(Path.GetInvalidFileNameChars())).Replace(" ", "_");
                    string fileName = $"Face_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{savedCount + 1}_{safeLabel}_{face.Confidence:P0}.png";
                    string filePath = Path.Combine(folder, fileName);

                    face.FaceCrop.Save(filePath, ImageFormat.Png);
                    savedCount++;
                }
            }

            return $"{folder} ({savedCount} yüz kaydedildi)";
        }
    }
}
