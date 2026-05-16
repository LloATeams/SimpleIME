using System;
using System.IO;
using System.Text.Json;

namespace GeoGwoIME
{
    public class IMESettings
    {
        private static readonly string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SimpleIME",
            "settings.json"
        );

        public bool ChineseMode { get; set; } = true;
        public bool FullWidthPunctuation { get; set; } = false;
        public bool ChinesePunctuation { get; set; } = true;
        public bool AutoSwitchToEnglish { get; set; } = false;
        public int CandidateCount { get; set; } = 9;
        public int AutoHideDelay { get; set; } = 5;

        public static IMESettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var json = File.ReadAllText(SettingsPath);
                    return JsonSerializer.Deserialize<IMESettings>(json) ?? new IMESettings();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load settings: {ex.Message}");
            }
            return new IMESettings();
        }

        public void Save()
        {
            try
            {
                var directory = Path.GetDirectoryName(SettingsPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                });
                File.WriteAllText(SettingsPath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to save settings: {ex.Message}");
            }
        }

        public void ToggleChineseMode()
        {
            ChineseMode = !ChineseMode;
            Save();
        }

        public void ToggleFullWidth()
        {
            FullWidthPunctuation = !FullWidthPunctuation;
            Save();
        }

        public void ToggleChinesePunctuation()
        {
            ChinesePunctuation = !ChinesePunctuation;
            Save();
        }
    }
}
