using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using NAudio.Wave;
using Vosk;

namespace SpeechApp.Services
{
    /// <summary>
    /// Mikrofondan gelen konuşmayı Vosk ile ÇEVRİMDIŞI olarak metne çevirir (Türkçe desteklenir).
    /// Mikrofon sesi NAudio ile 16 kHz, 16 bit, mono olarak alınır.
    /// NOT: Olaylar arka plan iş parçacığından gelebilir; formda Invoke kullanılmalıdır.
    /// </summary>
    public class SpeechToTextService : IDisposable
    {
        private const int SampleRate = 16000;

        private readonly object _lock = new object();
        private Model _model;
        private VoskRecognizer _recognizer;
        private WaveInEvent _waveIn;
        private bool _disposed;

        public bool IsListening { get; private set; }
        public string LoadedModelPath { get; private set; }

        public bool IsModelLoaded
        {
            get { return _recognizer != null; }
        }

        /// <summary>Bir cümle tamamlandığında (kesin sonuç).</summary>
        public event EventHandler<RecognitionResultItem> Recognized;

        /// <summary>Konuşma devam ederken anlık (geçici) sonuç.</summary>
        public event EventHandler<string> PartialRecognized;

        /// <summary>Mikrofon ses seviyesi (0-100).</summary>
        public event EventHandler<int> AudioLevelChanged;

        public event EventHandler ListeningStateChanged;
        public event EventHandler<string> ErrorOccurred;

        /// <summary>Bilgisayardaki mikrofonların adları (index = aygıt numarası).</summary>
        public static List<string> GetMicrophones()
        {
            var list = new List<string>();
            try
            {
                for (int i = 0; i < WaveInEvent.DeviceCount; i++)
                    list.Add(WaveInEvent.GetCapabilities(i).ProductName);
            }
            catch (Exception)
            {
                // Ses sürücüsü sorunu: boş liste döner, form kullanıcıyı bilgilendirir
            }
            return list;
        }

        /// <summary>Vosk modelini yükler. Uzun sürebilir (birkaç saniye), arka planda çağrılması önerilir.</summary>
        public void LoadModel(string modelPath)
        {
            StopListening();

            if (!VoskModelManager.IsValidModelFolder(modelPath))
                throw new SpeechServiceException("Geçerli bir Vosk model klasörü değil:\n" + modelPath);

            foreach (char c in modelPath)
            {
                if (c > 127)
                    throw new SpeechServiceException(
                        "Model klasörü yolu Türkçe/özel karakter içeriyor. Vosk bu yolu açamaz.\n" +
                        "Modeli 'C:\\VoskModels' gibi İngilizce karakterli bir klasöre taşıyın:\n" + modelPath);
            }

            lock (_lock)
            {
                DisposeRecognizer();
                try
                {
                    global::Vosk.Vosk.SetLogLevel(-1); // Konsol çıktısını kapat
                    _model = new Model(modelPath);
                    if (!HasNativeHandle(_model))
                        throw new SpeechServiceException("Vosk modeli yüklenemedi (dosyalar bozuk olabilir).");

                    _recognizer = new VoskRecognizer(_model, SampleRate);
                    _recognizer.SetWords(true); // Kelime bazında güven skoru için
                }
                catch (SpeechServiceException)
                {
                    DisposeRecognizer();
                    throw;
                }
                catch (Exception ex)
                {
                    DisposeRecognizer();
                    throw new SpeechServiceException(
                        "Vosk başlatılamadı: " + ex.Message +
                        "\n(Projenin x64 olarak derlendiğinden emin olun.)", ex);
                }
                LoadedModelPath = modelPath;
            }
        }

        public void StartListening(int deviceNumber)
        {
            if (!IsModelLoaded)
                throw new SpeechServiceException("Önce konuşma tanıma modeli yüklenmelidir.");
            if (IsListening)
                return;
            if (WaveInEvent.DeviceCount == 0)
                throw new SpeechServiceException(
                    "Mikrofon bulunamadı. Bir mikrofon bağlayın ve Ayarlar > Gizlilik > Mikrofon bölümünden " +
                    "masaüstü uygulamalarına izin verin.");

            lock (_lock) { _recognizer.Reset(); }

            _waveIn = new WaveInEvent
            {
                DeviceNumber = deviceNumber,
                WaveFormat = new WaveFormat(SampleRate, 16, 1),
                BufferMilliseconds = 100
            };
            _waveIn.DataAvailable += WaveIn_DataAvailable;
            _waveIn.RecordingStopped += WaveIn_RecordingStopped;

            try
            {
                _waveIn.StartRecording();
            }
            catch (Exception ex)
            {
                DisposeWaveIn();
                throw new SpeechServiceException(
                    "Mikrofon açılamadı: " + ex.Message +
                    "\nMikrofonun başka bir uygulama tarafından kullanılmadığından ve izin verildiğinden emin olun.", ex);
            }

            IsListening = true;
            OnListeningStateChanged();
        }

        public void StopListening()
        {
            if (_waveIn == null || !IsListening)
                return;
            _waveIn.StopRecording(); // RecordingStopped olayında son sonuç alınır
        }

        private void WaveIn_DataAvailable(object sender, WaveInEventArgs e)
        {
            if (e.BytesRecorded == 0) return;

            ReportAudioLevel(e.Buffer, e.BytesRecorded);

            string json;
            bool isFinal;
            lock (_lock)
            {
                if (_recognizer == null) return;
                isFinal = _recognizer.AcceptWaveform(e.Buffer, e.BytesRecorded);
                json = isFinal ? _recognizer.Result() : _recognizer.PartialResult();
            }

            if (isFinal)
                RaiseFinal(json);
            else if (PartialRecognized != null)
                PartialRecognized(this, ReadString(json, "partial"));
        }

        private void WaveIn_RecordingStopped(object sender, StoppedEventArgs e)
        {
            string json = null;
            lock (_lock)
            {
                if (_recognizer != null)
                    json = _recognizer.FinalResult(); // Yarım kalan cümleyi de al
            }
            if (json != null)
                RaiseFinal(json);

            DisposeWaveIn();
            IsListening = false;
            if (PartialRecognized != null) PartialRecognized(this, string.Empty);
            if (AudioLevelChanged != null) AudioLevelChanged(this, 0);
            OnListeningStateChanged();

            if (e.Exception != null && ErrorOccurred != null)
                ErrorOccurred(this, "Mikrofon kaydı beklenmedik şekilde durdu: " + e.Exception.Message);
        }

        /// <summary>Vosk sonucunu ("text" + kelime güvenleri) ayrıştırıp olayı tetikler.</summary>
        private void RaiseFinal(string json)
        {
            string text = ReadString(json, "text");
            if (string.IsNullOrWhiteSpace(text) || Recognized == null)
                return;

            float confidence = 1f;
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement words;
                    if (doc.RootElement.TryGetProperty("result", out words) && words.GetArrayLength() > 0)
                    {
                        float sum = 0;
                        foreach (JsonElement w in words.EnumerateArray())
                            sum += (float)w.GetProperty("conf").GetDouble();
                        confidence = sum / words.GetArrayLength();
                    }
                }
            }
            catch (Exception)
            {
                // Güven bilgisi yoksa 1 kabul edilir
            }

            Recognized(this, new RecognitionResultItem(DateTime.Now, text, confidence));
        }

        private static string ReadString(string json, string property)
        {
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement el;
                    return doc.RootElement.TryGetProperty(property, out el) ? el.GetString() ?? string.Empty : string.Empty;
                }
            }
            catch (JsonException)
            {
                return string.Empty;
            }
        }

        /// <summary>16 bit örneklerden tepe değeri hesaplayıp 0-100 aralığında bildirir.</summary>
        private void ReportAudioLevel(byte[] buffer, int bytes)
        {
            if (AudioLevelChanged == null) return;

            int peak = 0;
            for (int i = 0; i + 1 < bytes; i += 2)
            {
                int sample = Math.Abs((int)BitConverter.ToInt16(buffer, i));
                if (sample > peak) peak = sample;
            }
            AudioLevelChanged(this, Math.Min(100, peak * 100 / 32768));
        }

        /// <summary>Vosk, model yüklenemezse hata fırlatmak yerine boş tutamaç oluşturur; bunu kontrol ederiz.</summary>
        private static bool HasNativeHandle(Model model)
        {
            FieldInfo field = typeof(Model).GetField("handle", BindingFlags.NonPublic | BindingFlags.Instance);
            if (field == null) return true; // Farklı sürüm: kontrol edilemiyor
            var handle = (HandleRef)field.GetValue(model);
            return handle.Handle != IntPtr.Zero;
        }

        private void OnListeningStateChanged()
        {
            if (ListeningStateChanged != null)
                ListeningStateChanged(this, EventArgs.Empty);
        }

        private void DisposeWaveIn()
        {
            if (_waveIn == null) return;
            _waveIn.DataAvailable -= WaveIn_DataAvailable;
            _waveIn.RecordingStopped -= WaveIn_RecordingStopped;
            _waveIn.Dispose();
            _waveIn = null;
        }

        private void DisposeRecognizer()
        {
            if (_recognizer != null) { _recognizer.Dispose(); _recognizer = null; }
            if (_model != null) { _model.Dispose(); _model = null; }
            LoadedModelPath = null;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            if (_waveIn != null)
            {
                try { _waveIn.StopRecording(); } catch (Exception) { }
                DisposeWaveIn();
            }
            lock (_lock) { DisposeRecognizer(); }
        }
    }

    /// <summary>Tek bir tanıma sonucu.</summary>
    public class RecognitionResultItem
    {
        public DateTime Time { get; private set; }
        public string Text { get; private set; }
        public float Confidence { get; private set; }

        public RecognitionResultItem(DateTime time, string text, float confidence)
        {
            Time = time;
            Text = text;
            Confidence = confidence;
        }

        public override string ToString()
        {
            return string.Format("[{0:HH:mm:ss}] (%{1:0}) {2}", Time, Confidence * 100, Text);
        }
    }
}
