using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SpeechApp.Services
{
    /// <summary>İndirilebilir Vosk konuşma tanıma modeli.</summary>
    public class VoskModelInfo
    {
        public string DisplayName { get; private set; }
        public string FolderName { get; private set; }
        public string SizeText { get; private set; }

        public VoskModelInfo(string displayName, string folderName, string sizeText)
        {
            DisplayName = displayName;
            FolderName = folderName;
            SizeText = sizeText;
        }

        public string DownloadUrl
        {
            get { return "https://alphacephei.com/vosk/models/" + FolderName + ".zip"; }
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }

    /// <summary>
    /// Vosk modellerini bulur, indirir ve açar.
    /// Modeller C:\ProgramData\YMH219-SpeechApp\models altında tutulur
    /// (Vosk Türkçe karakterli klasör yollarını açamadığı için kullanıcı klasörü yerine bu konum seçildi).
    /// </summary>
    public class VoskModelManager
    {
        public static readonly List<VoskModelInfo> Catalog = new List<VoskModelInfo>
        {
            new VoskModelInfo("Türkçe (vosk-model-small-tr-0.3)", "vosk-model-small-tr-0.3", "~35 MB"),
            new VoskModelInfo("English (vosk-model-small-en-us-0.15)", "vosk-model-small-en-us-0.15", "~40 MB")
        };

        public string ModelsRoot { get; private set; }

        public VoskModelManager()
        {
            ModelsRoot = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "YMH219-SpeechApp", "models");
        }

        /// <summary>Model kuruluysa klasör yolunu, değilse null döndürür.</summary>
        public string FindInstalledModel(VoskModelInfo model)
        {
            if (!Directory.Exists(ModelsRoot))
                return null;

            return Directory.GetDirectories(ModelsRoot, model.FolderName, SearchOption.AllDirectories)
                .FirstOrDefault(IsValidModelFolder);
        }

        /// <summary>Klasör bir Vosk modeli mi? (am/final.mdl ve conf/model.conf bulunmalı)</summary>
        public static bool IsValidModelFolder(string folder)
        {
            return Directory.Exists(folder)
                && File.Exists(Path.Combine(folder, "am", "final.mdl"))
                && File.Exists(Path.Combine(folder, "conf", "model.conf"));
        }

        /// <summary>Modeli internetten indirir ve açar. progress: 0..100</summary>
        public async Task<string> DownloadAsync(VoskModelInfo model, IProgress<int> progress, CancellationToken token)
        {
            Directory.CreateDirectory(ModelsRoot);
            string zipPath = Path.Combine(ModelsRoot, model.FolderName + ".zip.part");

            try
            {
                using (var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) })
                using (HttpResponseMessage response = await http.GetAsync(model.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, token))
                {
                    response.EnsureSuccessStatusCode();
                    long? total = response.Content.Headers.ContentLength;

                    using (Stream src = await response.Content.ReadAsStreamAsync())
                    using (var dst = new FileStream(zipPath, FileMode.Create, FileAccess.Write))
                    {
                        var buffer = new byte[81920];
                        long read = 0;
                        int n;
                        while ((n = await src.ReadAsync(buffer, 0, buffer.Length, token)) > 0)
                        {
                            await dst.WriteAsync(buffer, 0, n, token);
                            read += n;
                            if (total.HasValue && progress != null)
                                progress.Report((int)(read * 100 / total.Value));
                        }
                    }
                }

                // Zip içinde model adıyla aynı klasör bulunur
                await Task.Run(() => ZipFile.ExtractToDirectory(zipPath, ModelsRoot, true), token);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (HttpRequestException ex)
            {
                throw new SpeechServiceException("Model indirilemedi. İnternet bağlantınızı kontrol edin.\n" + ex.Message, ex);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)
            {
                throw new SpeechServiceException("Model dosyası kaydedilemedi / açılamadı: " + ex.Message, ex);
            }
            finally
            {
                try { if (File.Exists(zipPath)) File.Delete(zipPath); } catch (Exception) { }
            }

            string folder = FindInstalledModel(model);
            if (folder == null)
                throw new SpeechServiceException("Model indirildi ancak klasör yapısı beklenenden farklı: " + ModelsRoot);
            return folder;
        }
    }
}
