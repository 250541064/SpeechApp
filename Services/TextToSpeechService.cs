using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NAudio.Wave;
using Windows.Media.SpeechSynthesis;
using WinCore = Windows.Media.Core;

namespace SpeechApp.Services
{
    /// <summary>Sesli okuma durumu.</summary>
    public enum TtsState
    {
        Ready,         // Boşta
        Synthesizing,  // Metin sese dönüştürülüyor
        Speaking,      // Çalıyor
        Paused         // Duraklatıldı
    }

    /// <summary>
    /// Windows'un modern konuşma sentezleyicisi (Windows.Media.SpeechSynthesis) ile metni sese çevirir,
    /// NAudio ile çalar. Eski SAPI'den farkı: "Microsoft Tolga" gibi Türkçe sesleri de görür.
    /// </summary>
    public class TextToSpeechService : IDisposable
    {
        private readonly SpeechSynthesizer _synth = new SpeechSynthesizer();
        private readonly List<WordCue> _cues = new List<WordCue>();
        private WaveOutEvent _output;
        private WaveFileReader _reader;
        private bool _disposed;

        public TtsState State { get; private set; }

        /// <summary>Son oluşturulan sesin WAV verisi (.wav olarak kaydetmek için).</summary>
        public byte[] LastAudio { get; private set; }

        public event EventHandler StateChanged;
        public event EventHandler<string> ErrorOccurred;

        /// <summary>Bilgisayarda yüklü tüm sesler.</summary>
        public static List<VoiceItem> GetVoices()
        {
            try
            {
                return SpeechSynthesizer.AllVoices
                    .Select(v => new VoiceItem(v.Id, v.DisplayName, v.Language, v.Gender.ToString()))
                    .OrderBy(v => v.Language).ThenBy(v => v.Name)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new SpeechServiceException("Windows ses listesi alınamadı: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Metni sese çevirip okumaya başlar.
        /// rate: -10 (yavaş) .. 10 (hızlı), volume: 0..100
        /// </summary>
        public async Task SpeakAsync(string text, VoiceItem voice, int rate, int volume)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new SpeechServiceException("Okunacak metin boş.");

            Stop();
            SetState(TtsState.Synthesizing);

            try
            {
                VoiceInformation info = voice == null ? null
                    : SpeechSynthesizer.AllVoices.FirstOrDefault(v => v.Id == voice.Id);
                if (info != null)
                    _synth.Voice = info;

                _synth.Options.SpeakingRate = MapRate(rate);
                _synth.Options.IncludeWordBoundaryMetadata = true; // Kelime vurgusu için zaman bilgisi

                using (SpeechSynthesisStream stream = await _synth.SynthesizeTextToStreamAsync(text))
                {
                    ReadWordCues(stream);

                    var ms = new MemoryStream();
                    using (Stream s = stream.AsStreamForRead())
                        await s.CopyToAsync(ms);
                    LastAudio = ms.ToArray();
                }
            }
            catch (Exception ex)
            {
                SetState(TtsState.Ready);
                throw new SpeechServiceException("Metin sese dönüştürülemedi: " + ex.Message, ex);
            }

            try
            {
                _reader = new WaveFileReader(new MemoryStream(LastAudio));
                _output = new WaveOutEvent();
                _output.Init(_reader);
                _output.Volume = Math.Max(0, Math.Min(100, volume)) / 100f;
                _output.PlaybackStopped += Output_PlaybackStopped;
                _output.Play();
                SetState(TtsState.Speaking);
            }
            catch (Exception ex)
            {
                DisposePlayback();
                SetState(TtsState.Ready);
                throw new SpeechServiceException("Ses çalınamadı. Hoparlör / kulaklık bağlı mı?\n" + ex.Message, ex);
            }
        }

        public void Pause()
        {
            if (State == TtsState.Speaking && _output != null)
            {
                _output.Pause();
                SetState(TtsState.Paused);
            }
        }

        public void Resume()
        {
            if (State == TtsState.Paused && _output != null)
            {
                _output.Play();
                SetState(TtsState.Speaking);
            }
        }

        public void Stop()
        {
            DisposePlayback();
            if (State != TtsState.Ready)
                SetState(TtsState.Ready);
        }

        /// <summary>Ses düzeyi okuma sırasında da değiştirilebilir (0..100).</summary>
        public void SetVolume(int volume)
        {
            if (_output != null)
                _output.Volume = Math.Max(0, Math.Min(100, volume)) / 100f;
        }

        /// <summary>O an okunan kelimenin metindeki konumu. Bilgi yoksa false döner.</summary>
        public bool TryGetCurrentWord(out int start, out int length)
        {
            start = 0;
            length = 0;
            if (_output == null || _reader == null || _cues.Count == 0)
                return false;

            double seconds = _output.GetPosition() / (double)_reader.WaveFormat.AverageBytesPerSecond;
            TimeSpan now = TimeSpan.FromSeconds(seconds);

            WordCue current = null;
            foreach (WordCue cue in _cues)
            {
                if (cue.Start <= now) current = cue;
                else break;
            }
            if (current == null)
                return false;

            start = current.TextStart;
            length = current.TextLength;
            return true;
        }

        private void ReadWordCues(SpeechSynthesisStream stream)
        {
            _cues.Clear();
            try
            {
                foreach (WinCore.TimedMetadataTrack track in stream.TimedMetadataTracks)
                {
                    if (track.Id == "SpeechSentence") continue; // Yalnızca kelime sınırları

                    foreach (WinCore.IMediaCue cue in track.Cues)
                    {
                        var speechCue = cue as WinCore.SpeechCue;
                        if (speechCue == null || speechCue.StartPositionInInput == null)
                            continue;

                        int s = speechCue.StartPositionInInput.Value;
                        int e = speechCue.EndPositionInInput ?? s;
                        _cues.Add(new WordCue(speechCue.StartTime, s, e - s + 1));
                    }
                }
                _cues.Sort((a, b) => a.Start.CompareTo(b.Start));
            }
            catch (Exception)
            {
                _cues.Clear(); // Vurgulama isteğe bağlıdır; hata okumayı engellemesin
            }
        }

        /// <summary>-10..10 kaydırıcı değerini Windows hız çarpanına (0.5x..3x) çevirir.</summary>
        private static double MapRate(int rate)
        {
            rate = Math.Max(-10, Math.Min(10, rate));
            return rate >= 0 ? 1.0 + rate * 0.2 : 1.0 + rate * 0.05;
        }

        private void Output_PlaybackStopped(object sender, StoppedEventArgs e)
        {
            // Okuma kendiliğinden bitti (veya ses aygıtı hatası)
            DisposePlayback();
            SetState(TtsState.Ready);

            if (e.Exception != null && ErrorOccurred != null)
                ErrorOccurred(this, "Ses çalma hatası: " + e.Exception.Message);
        }

        private void DisposePlayback()
        {
            if (_output != null)
            {
                _output.PlaybackStopped -= Output_PlaybackStopped;
                try { _output.Stop(); } catch (Exception) { }
                _output.Dispose();
                _output = null;
            }
            if (_reader != null)
            {
                _reader.Dispose();
                _reader = null;
            }
        }

        private void SetState(TtsState state)
        {
            State = state;
            if (StateChanged != null)
                StateChanged(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            DisposePlayback();
            _synth.Dispose();
        }

        /// <summary>Bir kelimenin ses içindeki başlangıç zamanı ve metindeki konumu.</summary>
        private class WordCue
        {
            public TimeSpan Start { get; private set; }
            public int TextStart { get; private set; }
            public int TextLength { get; private set; }

            public WordCue(TimeSpan start, int textStart, int textLength)
            {
                Start = start;
                TextStart = textStart;
                TextLength = textLength;
            }
        }
    }

    /// <summary>ComboBox'ta gösterilecek ses bilgisi.</summary>
    public class VoiceItem
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public string Language { get; private set; }
        public string Gender { get; private set; }

        public VoiceItem(string id, string name, string language, string gender)
        {
            Id = id;
            Name = name;
            Language = language;
            Gender = gender;
        }

        public override string ToString()
        {
            return Name + " (" + Language + ")";
        }
    }
}
