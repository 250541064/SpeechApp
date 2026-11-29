using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SpeechApp.Services;

namespace SpeechApp
{
    /// <summary>
    /// Text-to-Speech ve Speech-to-Text işlemlerini tek pencerede sunan ana form.
    /// Ses işlemleri servis sınıflarındadır; form yalnızca arayüzü yönetir.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly TextToSpeechService _tts = new TextToSpeechService();
        private readonly SpeechToTextService _stt = new SpeechToTextService();
        private readonly VoskModelManager _models = new VoskModelManager();
        private readonly List<RecognitionResultItem> _results = new List<RecognitionResultItem>();
        private CancellationTokenSource _downloadCts;
        private bool _modelLoading;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            rtbTts.HideSelection = false; // Okunan kelime vurgusu görünsün

            _tts.StateChanged += Tts_StateChanged;
            _tts.ErrorOccurred += (s, msg) => RunOnUi(() => ShowError(msg));

            _stt.Recognized += Stt_Recognized;
            _stt.PartialRecognized += Stt_PartialRecognized;
            _stt.AudioLevelChanged += Stt_AudioLevelChanged;
            _stt.ListeningStateChanged += Stt_ListeningStateChanged;
            _stt.ErrorOccurred += (s, msg) => RunOnUi(() => ShowError(msg));

            LoadVoices();
            LoadMicrophones();

            cmbModel.Items.AddRange(VoskModelManager.Catalog.ToArray());
            cmbModel.SelectedIndex = 0; // Türkçe -> cmbModel_SelectedIndexChanged modeli yükler

            UpdateActiveLabel();
        }

        // =====================================================================
        //  TEXT-TO-SPEECH
        // =====================================================================

        private void LoadVoices()
        {
            try
            {
                List<VoiceItem> voices = TextToSpeechService.GetVoices();
                cmbVoices.Items.AddRange(voices.ToArray());

                int tr = voices.FindIndex(v => v.Language.StartsWith("tr", StringComparison.OrdinalIgnoreCase));
                if (voices.Count > 0)
                    cmbVoices.SelectedIndex = tr >= 0 ? tr : 0;

                if (voices.Count == 0)
                {
                    grpTts.Enabled = false;
                    SetTtsState("Durum: Bilgisayarda ses bulunamadı", Color.Firebrick);
                }
                else if (tr < 0)
                {
                    SetTtsState("Türkçe ses yok: Ayarlar > Saat ve Dil > Konuşma > Ses ekle", Color.DarkOrange);
                }
            }
            catch (SpeechServiceException ex)
            {
                grpTts.Enabled = false;
                SetTtsState("Durum: Kullanılamıyor", Color.Firebrick);
                ShowError(ex.Message);
            }
        }

        private async void btnSpeak_Click(object sender, EventArgs e)
        {
            try
            {
                await _tts.SpeakAsync(rtbTts.Text, cmbVoices.SelectedItem as VoiceItem, trkRate.Value, trkVolume.Value);
            }
            catch (SpeechServiceException ex)
            {
                MessageBox.Show(ex.Message, "Text-to-Speech", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (_tts.State == TtsState.Speaking)
                _tts.Pause();
            else if (_tts.State == TtsState.Paused)
                _tts.Resume();
        }

        private void btnStopSpeak_Click(object sender, EventArgs e)
        {
            _tts.Stop();
        }

        private void btnClearTts_Click(object sender, EventArgs e)
        {
            _tts.Stop();
            rtbTts.Clear();
            rtbTts.Focus();
        }

        private void btnLoadTxt_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                rtbTts.Text = File.ReadAllText(openFileDialog.FileName, Encoding.UTF8);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                ShowError("Dosya okunamadı: " + ex.Message);
            }
        }

        private void btnSaveWav_Click(object sender, EventArgs e)
        {
            if (_tts.LastAudio == null)
            {
                MessageBox.Show("Önce bir metni 'Oku' ile seslendirin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            saveFileDialog.Filter = "WAV ses dosyası (*.wav)|*.wav";
            saveFileDialog.DefaultExt = "wav";
            saveFileDialog.FileName = "seslendirme_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".wav";
            if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                File.WriteAllBytes(saveFileDialog.FileName, _tts.LastAudio);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                ShowError("Dosya yazılamadı: " + ex.Message);
            }
        }

        private void cmbVoices_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ses, bir sonraki "Oku" işleminde kullanılır
        }

        private void trkRate_Scroll(object sender, EventArgs e)
        {
            lblRate.Text = "Hız: " + trkRate.Value;
        }

        private void trkVolume_Scroll(object sender, EventArgs e)
        {
            lblVolume.Text = "Düzey: " + trkVolume.Value;
            _tts.SetVolume(trkVolume.Value); // Okuma sırasında da etkili
        }

        private void Tts_StateChanged(object sender, EventArgs e)
        {
            RunOnUi(() =>
            {
                switch (_tts.State)
                {
                    case TtsState.Synthesizing:
                        SetTtsState("Durum: Ses hazırlanıyor...", Color.SteelBlue);
                        break;
                    case TtsState.Speaking:
                        SetTtsState("Durum: Okunuyor...", Color.ForestGreen);
                        btnPause.Text = "❚❚ Duraklat";
                        wordTimer.Start();
                        break;
                    case TtsState.Paused:
                        SetTtsState("Durum: Duraklatıldı", Color.DarkOrange);
                        btnPause.Text = "▶ Devam";
                        break;
                    default:
                        SetTtsState("Durum: Hazır", SystemColors.ControlText);
                        btnPause.Text = "❚❚ Duraklat";
                        wordTimer.Stop();
                        rtbTts.Select(0, 0);
                        break;
                }

                bool busy = _tts.State != TtsState.Ready;
                btnSpeak.Enabled = _tts.State != TtsState.Synthesizing;
                btnPause.Enabled = _tts.State == TtsState.Speaking || _tts.State == TtsState.Paused;
                btnStopSpeak.Enabled = busy;
                rtbTts.ReadOnly = busy;
                UpdateActiveLabel();
            });
        }

        /// <summary>Okunan kelimeyi metin üzerinde seçerek vurgular.</summary>
        private void wordTimer_Tick(object sender, EventArgs e)
        {
            int start, length;
            if (_tts.TryGetCurrentWord(out start, out length) && start + length <= rtbTts.TextLength)
            {
                if (rtbTts.SelectionStart != start || rtbTts.SelectionLength != length)
                    rtbTts.Select(start, length);
            }
        }

        private void SetTtsState(string text, Color color)
        {
            lblTtsState.Text = text;
            lblTtsState.ForeColor = color;
        }

        // =====================================================================
        //  SPEECH-TO-TEXT
        // =====================================================================

        private void LoadMicrophones()
        {
            List<string> mics = SpeechToTextService.GetMicrophones();
            cmbMic.Items.AddRange(mics.ToArray());
            if (mics.Count > 0)
                cmbMic.SelectedIndex = 0;
            else
                cmbMic.Items.Add("(Mikrofon bulunamadı)");
        }

        private async void cmbModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            var model = cmbModel.SelectedItem as VoskModelInfo;
            if (model == null) return;

            string path = _models.FindInstalledModel(model);
            if (path == null)
            {
                SetModelState("Model kurulu değil → 'Modeli İndir' (" + model.SizeText + ", bir kez)", Color.DarkOrange);
                UpdateSttButtons();
                return;
            }
            await LoadModelAsync(path);
        }

        private async Task LoadModelAsync(string path)
        {
            _modelLoading = true;
            UpdateSttButtons();
            SetModelState("Model yükleniyor...", Color.SteelBlue);
            try
            {
                // Model yükleme birkaç saniye sürebilir; arayüz donmasın diye arka planda
                await Task.Run(() => _stt.LoadModel(path));
                SetModelState("Model hazır: " + Path.GetFileName(path), Color.ForestGreen);
            }
            catch (SpeechServiceException ex)
            {
                SetModelState("Model yüklenemedi", Color.Firebrick);
                ShowError(ex.Message);
            }
            finally
            {
                _modelLoading = false;
                UpdateSttButtons();
            }
        }

        private async void btnDownloadModel_Click(object sender, EventArgs e)
        {
            var model = cmbModel.SelectedItem as VoskModelInfo;
            if (model == null) return;

            // İndirme sürüyorsa buton "İptal" işlevi görür
            if (_downloadCts != null)
            {
                _downloadCts.Cancel();
                return;
            }

            _downloadCts = new CancellationTokenSource();
            btnDownloadModel.Text = "İptal";
            cmbModel.Enabled = false;
            progressDownload.Value = 0;
            SetModelState("İndiriliyor: " + model.DownloadUrl, Color.SteelBlue);

            try
            {
                var progress = new Progress<int>(p => progressDownload.Value = Math.Max(0, Math.Min(100, p)));
                string path = await _models.DownloadAsync(model, progress, _downloadCts.Token);
                progressDownload.Value = 100;
                await LoadModelAsync(path);
            }
            catch (OperationCanceledException)
            {
                SetModelState("İndirme iptal edildi.", Color.DarkOrange);
            }
            catch (SpeechServiceException ex)
            {
                SetModelState("İndirme başarısız", Color.Firebrick);
                ShowError(ex.Message + "\n\nAlternatif: Modeli tarayıcıyla indirip şu klasöre açın:\n" + _models.ModelsRoot);
            }
            finally
            {
                _downloadCts.Dispose();
                _downloadCts = null;
                btnDownloadModel.Text = "Modeli İndir";
                cmbModel.Enabled = true;
                UpdateSttButtons();
            }
        }

        private void btnListen_Click(object sender, EventArgs e)
        {
            try
            {
                _stt.StartListening(Math.Max(0, cmbMic.SelectedIndex));
            }
            catch (SpeechServiceException ex)
            {
                MessageBox.Show(ex.Message, "Speech-to-Text Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStopListen_Click(object sender, EventArgs e)
        {
            _stt.StopListening();
        }

        private void btnClearStt_Click(object sender, EventArgs e)
        {
            rtbStt.Clear();
            lstResults.Items.Clear();
            lblPartial.Text = string.Empty;
            _results.Clear();
        }

        private void btnSaveStt_Click(object sender, EventArgs e)
        {
            if (rtbStt.TextLength == 0)
            {
                MessageBox.Show("Kaydedilecek metin yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            saveFileDialog.Filter = "Metin dosyası (*.txt)|*.txt";
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.FileName = "konusma_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
            if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                using (var writer = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                {
                    writer.WriteLine("== Tanınan metin ==");
                    writer.WriteLine(rtbStt.Text);
                    writer.WriteLine();
                    writer.WriteLine("== Zaman damgalı sonuçlar ==");
                    foreach (RecognitionResultItem item in _results)
                        writer.WriteLine(item.ToString());
                }
                MessageBox.Show("Metin kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                ShowError("Dosya yazılamadı: " + ex.Message);
            }
        }

        private void Stt_Recognized(object sender, RecognitionResultItem item)
        {
            RunOnUi(() =>
            {
                _results.Add(item);
                rtbStt.AppendText(item.Text + " ");
                rtbStt.ScrollToCaret();
                lstResults.Items.Add(item.ToString());
                lstResults.TopIndex = lstResults.Items.Count - 1;
                lblPartial.Text = string.Empty;
            });
        }

        private void Stt_PartialRecognized(object sender, string text)
        {
            RunOnUi(() => lblPartial.Text = string.IsNullOrEmpty(text) ? string.Empty : "… " + text);
        }

        private void Stt_AudioLevelChanged(object sender, int level)
        {
            RunOnUi(() => progressMic.Value = Math.Max(0, Math.Min(100, level)));
        }

        private void Stt_ListeningStateChanged(object sender, EventArgs e)
        {
            RunOnUi(() =>
            {
                bool listening = _stt.IsListening;
                lblSttState.Text = listening ? "Durum: Dinleniyor... konuşabilirsiniz" : "Durum: Hazır";
                lblSttState.ForeColor = listening ? Color.ForestGreen : SystemColors.ControlText;
                UpdateSttButtons();
                UpdateActiveLabel();
            });
        }

        private void UpdateSttButtons()
        {
            bool listening = _stt.IsListening;
            bool busy = _modelLoading || _downloadCts != null;

            btnListen.Enabled = !listening && !busy && _stt.IsModelLoaded && cmbMic.SelectedIndex >= 0;
            btnStopListen.Enabled = listening;
            cmbModel.Enabled = !listening && !busy;
            cmbMic.Enabled = !listening;
            btnDownloadModel.Enabled = !listening && !_modelLoading;
        }

        private void SetModelState(string text, Color color)
        {
            lblModelState.Text = text;
            lblModelState.ForeColor = color;
        }

        // =====================================================================
        //  ORTAK
        // =====================================================================

        private void UpdateActiveLabel()
        {
            var active = new List<string>();
            if (_tts.State == TtsState.Synthesizing) active.Add("Ses hazırlanıyor");
            if (_tts.State == TtsState.Speaking) active.Add("Sesli okuma");
            if (_tts.State == TtsState.Paused) active.Add("Sesli okuma (duraklatıldı)");
            if (_stt.IsListening) active.Add("Mikrofon dinleniyor");

            lblActive.Text = "Aktif işlem: " + (active.Count == 0 ? "Yok" : string.Join(" + ", active));
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void RunOnUi(Action action)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            try
            {
                if (InvokeRequired)
                    BeginInvoke(action);
                else
                    action();
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_downloadCts != null) _downloadCts.Cancel();
            wordTimer.Stop();
            _stt.Dispose();
            _tts.Dispose();
        }
    }
}
