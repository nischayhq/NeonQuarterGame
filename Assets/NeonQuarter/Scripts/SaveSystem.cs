using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
namespace NeonQuarter
{
    /// <summary>Local single-owner persistence. Backup recovery, version gates, no type-name deserialization.</summary>
    public sealed class SaveSystem
    {
        private readonly string path;
        private readonly object gate = new object();
        private bool recoveredBackup;
        private string migrationSource;
        public string LastWarning { get; private set; }
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.None, MaxDepth = 16,
            MissingMemberHandling = MissingMemberHandling.Ignore, Formatting = Formatting.Indented,
            FloatParseHandling = FloatParseHandling.Double
        };
        public SaveSystem(string directory)
        {
            if (string.IsNullOrWhiteSpace(directory)) throw new ArgumentException(nameof(directory));
            path = Path.Combine(directory, "progress.json");
        }
        public ProgressData Load()
        {
            lock (gate)
            {
                LastWarning = null;
                foreach (string candidate in new[] { path, path + ".bak" })
                {
                    if (!File.Exists(candidate)) continue;
                    try
                    {
                        if (new FileInfo(candidate).Length > 65536) throw new InvalidDataException("Oversized save.");
                        var data = JsonConvert.DeserializeObject<ProgressData>(File.ReadAllText(candidate), Settings);
                        if (data == null) throw new InvalidDataException("Empty save.");
                        // Never downgrade or overwrite a future schema, even when an older backup exists.
                        if (data.SchemaVersion > 3) throw new NotSupportedException("Save created by a newer game version.");
                        bool migrating=data.SchemaVersion<3;data.Migrate();data.Validate();
                        migrationSource=migrating?candidate:null;recoveredBackup=candidate!=path;return data;
                    }
                    catch (NotSupportedException) { throw; }
                    catch (Exception ex) when (ex is IOException || ex is JsonException || ex is InvalidOperationException || ex is UnauthorizedAccessException)
                    { LastWarning = "Save recovery: " + ex.Message; }
                }
                if (File.Exists(path) || File.Exists(path + ".bak"))
                    throw new InvalidDataException("No valid save or backup. Original files retained.");
                return new ProgressData();
            }
        }
        public void Save(ProgressData data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            data=data.Copy();data.StoreCurrentBuild();data.Validate();
            lock (gate)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                if(migrationSource!=null && !File.Exists(path+".pre-v3.bak"))File.Copy(migrationSource,path+".pre-v3.bak",false);
                byte[] bytes = new UTF8Encoding(false).GetBytes(JsonConvert.SerializeObject(data, Settings));
                string temp = path + ".tmp";
                using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
                { stream.Write(bytes, 0, bytes.Length); stream.Flush(true); }
                if (!File.Exists(path)) { File.Move(temp, path); return; }
                if (recoveredBackup)
                {
                    // Keep the known-good backup while replacing the corrupt primary.
                    File.Delete(path); File.Move(temp, path); recoveredBackup = false; return;
                }
                try { File.Replace(temp, path, path + ".bak"); }
                catch (PlatformNotSupportedException) { ReplacePortable(temp); }
            }
        }
        private void ReplacePortable(string temp)
        {
            // The backup remains recoverable if the process dies between delete and rename.
            File.Copy(path, path + ".bak", true); File.Delete(path); File.Move(temp, path);
        }
    }
}
