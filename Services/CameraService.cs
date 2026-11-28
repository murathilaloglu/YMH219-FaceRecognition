using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCvSharp;

namespace YMH219_FaceRecognition.Services
{
    /// <summary>
    /// Web kamerasından canlı video akışını yakalayan asenkron servis.
    /// </summary>
    public class CameraService : IDisposable
    {
        private VideoCapture? _capture;
        private CancellationTokenSource? _cts;

        public bool IsRunning { get; private set; } = false;
        public int CameraIndex { get; private set; } = 0;

        public event Action<Mat>? OnFrameCaptured;
        public event Action<string>? OnError;
        public event Action<bool>? OnStateChanged;

        public void Start(int cameraIndex = 0)
        {
            if (IsRunning) return;

            CameraIndex = cameraIndex;
            try
            {
                _capture = new VideoCapture(cameraIndex);
                if (!_capture.IsOpened())
                {
                    OnError?.Invoke("Kamera aygıtı açılamadı veya sistemde bağlı bir kamera bulunamadı.");
                    _capture.Dispose();
                    _capture = null;
                    return;
                }

                _capture.FrameWidth = 640;
                _capture.FrameHeight = 480;

                _cts = new CancellationTokenSource();
                IsRunning = true;
                OnStateChanged?.Invoke(true);

                _ = CaptureLoopAsync(_cts.Token);
            }
            catch (Exception ex)
            {
                IsRunning = false;
                OnStateChanged?.Invoke(false);
                OnError?.Invoke($"Kamera başlatılırken hata oluştu: {ex.Message}");
            }
        }

        public void Stop()
        {
            if (!IsRunning) return;

            IsRunning = false;
            _cts?.Cancel();

            try
            {
                _capture?.Release();
                _capture?.Dispose();
            }
            catch { }

            _capture = null;
            OnStateChanged?.Invoke(false);
        }

        private async Task CaptureLoopAsync(CancellationToken token)
        {
            using var frame = new Mat();
            while (!token.IsCancellationRequested && IsRunning && _capture != null && _capture.IsOpened())
            {
                try
                {
                    if (_capture.Read(frame) && !frame.Empty())
                    {
                        OnFrameCaptured?.Invoke(frame.Clone());
                    }

                    // ~30 FPS kare aralığı (33 ms)
                    await Task.Delay(33, token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    if (IsRunning)
                    {
                        OnError?.Invoke($"Kare okuma hatası: {ex.Message}");
                    }
                    break;
                }
            }

            Stop();
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
