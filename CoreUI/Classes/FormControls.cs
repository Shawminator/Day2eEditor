using System.Text.Json;

namespace Day2eEditor
{
    public static class SettingsManager
    {
        private static string SettingsPath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Day2eEditor", "settings.json");

        public static AppSettings Load()
        {
            if (!File.Exists(SettingsPath))
                return null;

            try
            {
                var json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
            catch (Exception ex)
            {
                // A damaged settings file only loses the window position, it shouldn't stop the editor starting
                Console.WriteLine($"[Settings] Could not read {SettingsPath}, using defaults: {ex.Message}");
                return null;
            }
        }

        public static void Save(AppSettings settings)
        {
            var dir = Path.GetDirectoryName(SettingsPath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsPath, json);
        }
    }
    public class AppSettings
    {
        public FormWindowState FormState { get; set; }
        public Point FormLocation { get; set; }
        public Size FormSize { get; set; }
        public bool ShowConsole { get; set; }
    }
}