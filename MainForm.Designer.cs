namespace SpeechApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpTts = new System.Windows.Forms.GroupBox();
            this.lblTtsText = new System.Windows.Forms.Label();
            this.rtbTts = new System.Windows.Forms.RichTextBox();
            this.lblVoice = new System.Windows.Forms.Label();
            this.cmbVoices = new System.Windows.Forms.ComboBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.trkRate = new System.Windows.Forms.TrackBar();
            this.lblVolume = new System.Windows.Forms.Label();
            this.trkVolume = new System.Windows.Forms.TrackBar();
            this.btnSpeak = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnStopSpeak = new System.Windows.Forms.Button();
            this.btnClearTts = new System.Windows.Forms.Button();
            this.btnLoadTxt = new System.Windows.Forms.Button();
            this.lblTtsState = new System.Windows.Forms.Label();
            this.grpStt = new System.Windows.Forms.GroupBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.cmbModel = new System.Windows.Forms.ComboBox();
            this.btnDownloadModel = new System.Windows.Forms.Button();
            this.progressDownload = new System.Windows.Forms.ProgressBar();
            this.lblModelState = new System.Windows.Forms.Label();
            this.lblMicDevice = new System.Windows.Forms.Label();
            this.cmbMic = new System.Windows.Forms.ComboBox();
            this.lblPartial = new System.Windows.Forms.Label();
            this.btnSaveWav = new System.Windows.Forms.Button();
            this.wordTimer = new System.Windows.Forms.Timer(this.components);
            this.btnListen = new System.Windows.Forms.Button();
            this.btnStopListen = new System.Windows.Forms.Button();
            this.btnClearStt = new System.Windows.Forms.Button();
            this.btnSaveStt = new System.Windows.Forms.Button();
            this.lblMic = new System.Windows.Forms.Label();
            this.progressMic = new System.Windows.Forms.ProgressBar();
            this.lblSttText = new System.Windows.Forms.Label();
            this.rtbStt = new System.Windows.Forms.RichTextBox();
            this.lblResults = new System.Windows.Forms.Label();
            this.lstResults = new System.Windows.Forms.ListBox();
            this.lblSttState = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblActive = new System.Windows.Forms.ToolStripStatusLabel();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.grpTts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkVolume)).BeginInit();
            this.grpStt.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // grpTts
            //
            this.grpTts.Controls.Add(this.lblTtsText);
            this.grpTts.Controls.Add(this.rtbTts);
            this.grpTts.Controls.Add(this.lblVoice);
            this.grpTts.Controls.Add(this.cmbVoices);
            this.grpTts.Controls.Add(this.lblRate);
            this.grpTts.Controls.Add(this.trkRate);
            this.grpTts.Controls.Add(this.lblVolume);
            this.grpTts.Controls.Add(this.trkVolume);
            this.grpTts.Controls.Add(this.btnSpeak);
            this.grpTts.Controls.Add(this.btnPause);
            this.grpTts.Controls.Add(this.btnStopSpeak);
            this.grpTts.Controls.Add(this.btnClearTts);
            this.grpTts.Controls.Add(this.btnLoadTxt);
            this.grpTts.Controls.Add(this.btnSaveWav);
            this.grpTts.Controls.Add(this.lblTtsState);
            this.grpTts.Location = new System.Drawing.Point(8, 8);
            this.grpTts.Name = "grpTts";
            this.grpTts.Size = new System.Drawing.Size(420, 512);
            this.grpTts.TabIndex = 0;
            this.grpTts.TabStop = false;
            this.grpTts.Text = "Text-to-Speech (Metni Sesli Oku)";
            //
            // lblTtsText
            //
            this.lblTtsText.AutoSize = true;
            this.lblTtsText.Location = new System.Drawing.Point(12, 22);
            this.lblTtsText.Name = "lblTtsText";
            this.lblTtsText.Text = "Okunacak metin:";
            //
            // rtbTts
            //
            this.rtbTts.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rtbTts.Location = new System.Drawing.Point(12, 42);
            this.rtbTts.Name = "rtbTts";
            this.rtbTts.Size = new System.Drawing.Size(396, 200);
            this.rtbTts.TabIndex = 0;
            this.rtbTts.Text = "Merhaba! Bu uygulama Nesne Tabanlı Programlama dersi için hazırlanmıştır.";
            //
            // lblVoice
            //
            this.lblVoice.AutoSize = true;
            this.lblVoice.Location = new System.Drawing.Point(12, 254);
            this.lblVoice.Name = "lblVoice";
            this.lblVoice.Text = "Ses:";
            //
            // cmbVoices
            //
            this.cmbVoices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVoices.Location = new System.Drawing.Point(90, 250);
            this.cmbVoices.Name = "cmbVoices";
            this.cmbVoices.Size = new System.Drawing.Size(318, 23);
            this.cmbVoices.TabIndex = 1;
            this.cmbVoices.SelectedIndexChanged += new System.EventHandler(this.cmbVoices_SelectedIndexChanged);
            //
            // lblRate
            //
            this.lblRate.AutoSize = true;
            this.lblRate.Location = new System.Drawing.Point(12, 290);
            this.lblRate.Name = "lblRate";
            this.lblRate.Text = "Hız: 0";
            //
            // trkRate
            //
            this.trkRate.Location = new System.Drawing.Point(90, 282);
            this.trkRate.Maximum = 10;
            this.trkRate.Minimum = -10;
            this.trkRate.Name = "trkRate";
            this.trkRate.Size = new System.Drawing.Size(318, 45);
            this.trkRate.TabIndex = 2;
            this.trkRate.Scroll += new System.EventHandler(this.trkRate_Scroll);
            //
            // lblVolume
            //
            this.lblVolume.AutoSize = true;
            this.lblVolume.Location = new System.Drawing.Point(12, 336);
            this.lblVolume.Name = "lblVolume";
            this.lblVolume.Text = "Düzey: 100";
            //
            // trkVolume
            //
            this.trkVolume.Location = new System.Drawing.Point(90, 328);
            this.trkVolume.Maximum = 100;
            this.trkVolume.Name = "trkVolume";
            this.trkVolume.Size = new System.Drawing.Size(318, 45);
            this.trkVolume.TabIndex = 3;
            this.trkVolume.TickFrequency = 10;
            this.trkVolume.Value = 100;
            this.trkVolume.Scroll += new System.EventHandler(this.trkVolume_Scroll);
            //
            // btnSpeak
            //
            this.btnSpeak.Location = new System.Drawing.Point(12, 380);
            this.btnSpeak.Name = "btnSpeak";
            this.btnSpeak.Size = new System.Drawing.Size(92, 32);
            this.btnSpeak.TabIndex = 4;
            this.btnSpeak.Text = "▶ Oku";
            this.btnSpeak.UseVisualStyleBackColor = true;
            this.btnSpeak.Click += new System.EventHandler(this.btnSpeak_Click);
            //
            // btnPause
            //
            this.btnPause.Enabled = false;
            this.btnPause.Location = new System.Drawing.Point(110, 380);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(100, 32);
            this.btnPause.TabIndex = 5;
            this.btnPause.Text = "❚❚ Duraklat";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            //
            // btnStopSpeak
            //
            this.btnStopSpeak.Enabled = false;
            this.btnStopSpeak.Location = new System.Drawing.Point(216, 380);
            this.btnStopSpeak.Name = "btnStopSpeak";
            this.btnStopSpeak.Size = new System.Drawing.Size(92, 32);
            this.btnStopSpeak.TabIndex = 6;
            this.btnStopSpeak.Text = "■ Durdur";
            this.btnStopSpeak.UseVisualStyleBackColor = true;
            this.btnStopSpeak.Click += new System.EventHandler(this.btnStopSpeak_Click);
            //
            // btnClearTts
            //
            this.btnClearTts.Location = new System.Drawing.Point(314, 380);
            this.btnClearTts.Name = "btnClearTts";
            this.btnClearTts.Size = new System.Drawing.Size(94, 32);
            this.btnClearTts.TabIndex = 7;
            this.btnClearTts.Text = "Temizle";
            this.btnClearTts.UseVisualStyleBackColor = true;
            this.btnClearTts.Click += new System.EventHandler(this.btnClearTts_Click);
            //
            // btnLoadTxt
            //
            this.btnLoadTxt.Location = new System.Drawing.Point(12, 420);
            this.btnLoadTxt.Name = "btnLoadTxt";
            this.btnLoadTxt.Size = new System.Drawing.Size(196, 28);
            this.btnLoadTxt.TabIndex = 8;
            this.btnLoadTxt.Text = "Dosyadan Metin Yükle (.txt)";
            this.btnLoadTxt.UseVisualStyleBackColor = true;
            this.btnLoadTxt.Click += new System.EventHandler(this.btnLoadTxt_Click);
            //
            // btnSaveWav
            //
            this.btnSaveWav.Location = new System.Drawing.Point(212, 420);
            this.btnSaveWav.Name = "btnSaveWav";
            this.btnSaveWav.Size = new System.Drawing.Size(196, 28);
            this.btnSaveWav.TabIndex = 9;
            this.btnSaveWav.Text = "Sesi Kaydet (.wav)";
            this.btnSaveWav.UseVisualStyleBackColor = true;
            this.btnSaveWav.Click += new System.EventHandler(this.btnSaveWav_Click);
            //
            // wordTimer
            //
            this.wordTimer.Interval = 50;
            this.wordTimer.Tick += new System.EventHandler(this.wordTimer_Tick);
            //
            // lblTtsState
            //
            this.lblTtsState.AutoSize = true;
            this.lblTtsState.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTtsState.Location = new System.Drawing.Point(12, 470);
            this.lblTtsState.Name = "lblTtsState";
            this.lblTtsState.Text = "Durum: Hazır";
            //
            // grpStt
            //
            this.grpStt.Controls.Add(this.lblModel);
            this.grpStt.Controls.Add(this.cmbModel);
            this.grpStt.Controls.Add(this.btnDownloadModel);
            this.grpStt.Controls.Add(this.progressDownload);
            this.grpStt.Controls.Add(this.lblModelState);
            this.grpStt.Controls.Add(this.lblMicDevice);
            this.grpStt.Controls.Add(this.cmbMic);
            this.grpStt.Controls.Add(this.lblPartial);
            this.grpStt.Controls.Add(this.btnListen);
            this.grpStt.Controls.Add(this.btnStopListen);
            this.grpStt.Controls.Add(this.btnClearStt);
            this.grpStt.Controls.Add(this.btnSaveStt);
            this.grpStt.Controls.Add(this.lblMic);
            this.grpStt.Controls.Add(this.progressMic);
            this.grpStt.Controls.Add(this.lblSttText);
            this.grpStt.Controls.Add(this.rtbStt);
            this.grpStt.Controls.Add(this.lblResults);
            this.grpStt.Controls.Add(this.lstResults);
            this.grpStt.Controls.Add(this.lblSttState);
            this.grpStt.Location = new System.Drawing.Point(436, 8);
            this.grpStt.Name = "grpStt";
            this.grpStt.Size = new System.Drawing.Size(416, 512);
            this.grpStt.TabIndex = 1;
            this.grpStt.TabStop = false;
            this.grpStt.Text = "Speech-to-Text (Konuşmayı Metne Çevir)";
            //
            // lblModel
            //
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(12, 26);
            this.lblModel.Name = "lblModel";
            this.lblModel.Text = "Model:";
            //
            // cmbModel
            //
            this.cmbModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModel.Location = new System.Drawing.Point(78, 22);
            this.cmbModel.Name = "cmbModel";
            this.cmbModel.Size = new System.Drawing.Size(206, 23);
            this.cmbModel.TabIndex = 0;
            this.cmbModel.SelectedIndexChanged += new System.EventHandler(this.cmbModel_SelectedIndexChanged);
            //
            // btnDownloadModel
            //
            this.btnDownloadModel.Location = new System.Drawing.Point(290, 20);
            this.btnDownloadModel.Name = "btnDownloadModel";
            this.btnDownloadModel.Size = new System.Drawing.Size(114, 27);
            this.btnDownloadModel.TabIndex = 1;
            this.btnDownloadModel.Text = "Modeli İndir";
            this.btnDownloadModel.UseVisualStyleBackColor = true;
            this.btnDownloadModel.Click += new System.EventHandler(this.btnDownloadModel_Click);
            //
            // progressDownload
            //
            this.progressDownload.Location = new System.Drawing.Point(12, 54);
            this.progressDownload.Name = "progressDownload";
            this.progressDownload.Size = new System.Drawing.Size(392, 10);
            //
            // lblModelState
            //
            this.lblModelState.AutoSize = true;
            this.lblModelState.Location = new System.Drawing.Point(12, 68);
            this.lblModelState.Name = "lblModelState";
            this.lblModelState.Text = "Model yüklenmedi";
            //
            // lblMicDevice
            //
            this.lblMicDevice.AutoSize = true;
            this.lblMicDevice.Location = new System.Drawing.Point(12, 94);
            this.lblMicDevice.Name = "lblMicDevice";
            this.lblMicDevice.Text = "Mikrofon:";
            //
            // cmbMic
            //
            this.cmbMic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMic.Location = new System.Drawing.Point(78, 90);
            this.cmbMic.Name = "cmbMic";
            this.cmbMic.Size = new System.Drawing.Size(326, 23);
            this.cmbMic.TabIndex = 2;
            //
            // lblPartial
            //
            this.lblPartial.AutoEllipsis = true;
            this.lblPartial.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblPartial.ForeColor = System.Drawing.Color.DimGray;
            this.lblPartial.Location = new System.Drawing.Point(12, 186);
            this.lblPartial.Name = "lblPartial";
            this.lblPartial.Size = new System.Drawing.Size(392, 20);
            this.lblPartial.Text = "";
            //
            // btnListen
            //
            this.btnListen.Location = new System.Drawing.Point(12, 122);
            this.btnListen.Name = "btnListen";
            this.btnListen.Size = new System.Drawing.Size(130, 32);
            this.btnListen.TabIndex = 1;
            this.btnListen.Text = "● Dinlemeyi Başlat";
            this.btnListen.UseVisualStyleBackColor = true;
            this.btnListen.Click += new System.EventHandler(this.btnListen_Click);
            //
            // btnStopListen
            //
            this.btnStopListen.Enabled = false;
            this.btnStopListen.Location = new System.Drawing.Point(148, 122);
            this.btnStopListen.Name = "btnStopListen";
            this.btnStopListen.Size = new System.Drawing.Size(90, 32);
            this.btnStopListen.TabIndex = 2;
            this.btnStopListen.Text = "■ Durdur";
            this.btnStopListen.UseVisualStyleBackColor = true;
            this.btnStopListen.Click += new System.EventHandler(this.btnStopListen_Click);
            //
            // btnClearStt
            //
            this.btnClearStt.Location = new System.Drawing.Point(244, 122);
            this.btnClearStt.Name = "btnClearStt";
            this.btnClearStt.Size = new System.Drawing.Size(76, 32);
            this.btnClearStt.TabIndex = 3;
            this.btnClearStt.Text = "Temizle";
            this.btnClearStt.UseVisualStyleBackColor = true;
            this.btnClearStt.Click += new System.EventHandler(this.btnClearStt_Click);
            //
            // btnSaveStt
            //
            this.btnSaveStt.Location = new System.Drawing.Point(326, 122);
            this.btnSaveStt.Name = "btnSaveStt";
            this.btnSaveStt.Size = new System.Drawing.Size(78, 32);
            this.btnSaveStt.TabIndex = 4;
            this.btnSaveStt.Text = "Kaydet";
            this.btnSaveStt.UseVisualStyleBackColor = true;
            this.btnSaveStt.Click += new System.EventHandler(this.btnSaveStt_Click);
            //
            // lblMic
            //
            this.lblMic.AutoSize = true;
            this.lblMic.Location = new System.Drawing.Point(12, 164);
            this.lblMic.Name = "lblMic";
            this.lblMic.Text = "Seviye:";
            //
            // progressMic
            //
            this.progressMic.Location = new System.Drawing.Point(78, 162);
            this.progressMic.Name = "progressMic";
            this.progressMic.Size = new System.Drawing.Size(326, 18);
            //
            // lblSttText
            //
            this.lblSttText.AutoSize = true;
            this.lblSttText.Location = new System.Drawing.Point(12, 206);
            this.lblSttText.Name = "lblSttText";
            this.lblSttText.Text = "Tanınan metin:";
            //
            // rtbStt
            //
            this.rtbStt.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rtbStt.Location = new System.Drawing.Point(12, 224);
            this.rtbStt.Name = "rtbStt";
            this.rtbStt.Size = new System.Drawing.Size(392, 110);
            this.rtbStt.TabIndex = 5;
            this.rtbStt.Text = "";
            //
            // lblResults
            //
            this.lblResults.AutoSize = true;
            this.lblResults.Location = new System.Drawing.Point(12, 340);
            this.lblResults.Name = "lblResults";
            this.lblResults.Text = "Sonuçlar (zaman damgası ve güven oranı):";
            //
            // lstResults
            //
            this.lstResults.HorizontalScrollbar = true;
            this.lstResults.IntegralHeight = false;
            this.lstResults.Location = new System.Drawing.Point(12, 358);
            this.lstResults.Name = "lstResults";
            this.lstResults.Size = new System.Drawing.Size(392, 106);
            this.lstResults.TabIndex = 6;
            //
            // lblSttState
            //
            this.lblSttState.AutoSize = true;
            this.lblSttState.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSttState.Location = new System.Drawing.Point(12, 470);
            this.lblSttState.Name = "lblSttState";
            this.lblSttState.Text = "Durum: Hazır";
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblActive });
            this.statusStrip.Location = new System.Drawing.Point(0, 528);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(860, 22);
            //
            // lblActive
            //
            this.lblActive.Name = "lblActive";
            this.lblActive.Text = "Aktif işlem: Yok";
            //
            // openFileDialog
            //
            this.openFileDialog.Filter = "Metin dosyası (*.txt)|*.txt";
            //
            // saveFileDialog
            //
            this.saveFileDialog.DefaultExt = "txt";
            this.saveFileDialog.Filter = "Metin dosyası (*.txt)|*.txt";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 550);
            this.Controls.Add(this.grpTts);
            this.Controls.Add(this.grpStt);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Speech-to-Text / Text-to-Speech";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.grpTts.ResumeLayout(false);
            this.grpTts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkVolume)).EndInit();
            this.grpStt.ResumeLayout(false);
            this.grpStt.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpTts;
        private System.Windows.Forms.Label lblTtsText;
        private System.Windows.Forms.RichTextBox rtbTts;
        private System.Windows.Forms.Label lblVoice;
        private System.Windows.Forms.ComboBox cmbVoices;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.TrackBar trkRate;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.TrackBar trkVolume;
        private System.Windows.Forms.Button btnSpeak;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnStopSpeak;
        private System.Windows.Forms.Button btnClearTts;
        private System.Windows.Forms.Button btnLoadTxt;
        private System.Windows.Forms.Label lblTtsState;
        private System.Windows.Forms.GroupBox grpStt;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.ComboBox cmbModel;
        private System.Windows.Forms.Button btnDownloadModel;
        private System.Windows.Forms.ProgressBar progressDownload;
        private System.Windows.Forms.Label lblModelState;
        private System.Windows.Forms.Label lblMicDevice;
        private System.Windows.Forms.ComboBox cmbMic;
        private System.Windows.Forms.Label lblPartial;
        private System.Windows.Forms.Button btnSaveWav;
        private System.Windows.Forms.Timer wordTimer;
        private System.Windows.Forms.Button btnListen;
        private System.Windows.Forms.Button btnStopListen;
        private System.Windows.Forms.Button btnClearStt;
        private System.Windows.Forms.Button btnSaveStt;
        private System.Windows.Forms.Label lblMic;
        private System.Windows.Forms.ProgressBar progressMic;
        private System.Windows.Forms.Label lblSttText;
        private System.Windows.Forms.RichTextBox rtbStt;
        private System.Windows.Forms.Label lblResults;
        private System.Windows.Forms.ListBox lstResults;
        private System.Windows.Forms.Label lblSttState;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblActive;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
    }
}
