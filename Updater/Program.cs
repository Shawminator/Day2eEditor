using System.IO.Compression;
using System.Diagnostics;

class Updater
{
    static async Task Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage: Updater <zipPath> <mainAppPid>");
            Console.WriteLine("       Updater --restart-only <mainAppPid>");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            return;
        }

        bool restartOnly = args.Contains("--restart-only");

        string zipPath = args[0];
        int? mainAppPid = args.Length >= 2 && int.TryParse(args[1], out var pid) ? pid : null;

        string baseDir = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string appDirectory = Directory.GetParent(baseDir)?.FullName ?? baseDir;

        if (mainAppPid.HasValue)
        {
            try
            {
                var proc = Process.GetProcessById(mainAppPid.Value);
                Console.WriteLine($"Waiting for MainApp (PID {mainAppPid.Value}) to exit...");
                proc.WaitForExit();
            }
            catch (ArgumentException)
            {
                
            }
        }
        else
        {
            while (Process.GetProcessesByName("Day2eEditor").Any())
            {
                await Task.Delay(500);
            }
        }

        if (!restartOnly)
        {
            Console.WriteLine("Extracting update...");
            try
            {
                using (FileStream fs = File.OpenRead(zipPath))
                {
                    using (ZipArchive zip = new ZipArchive(fs))
                    {
                        ExtractToDirectory(zip, appDirectory, true);
                    }
                }
                File.Delete(zipPath);
                Console.WriteLine("Update applied.");
            }
            catch (Exception ex)
            {
                // Don't leave the user without an editor: report the problem, then restart it anyway.
                // The zip is kept so the update can be retried.
                Console.WriteLine($"Update failed: {ex.Message}");
                Console.WriteLine("Some files may not have been updated. The editor will restart; if it still reports the old version,");
                Console.WriteLine("download the latest release from GitHub and copy it over the editor's folder.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
        else
        {
            Console.WriteLine("Restart-only mode, skipping extraction.");
        }

        RestartMainApp(appDirectory);
    }

    private static void RestartMainApp(string appDirectory)
    {
        string mainAppExe = Path.Combine(appDirectory, "Day2eEditor.exe");
        if (File.Exists(mainAppExe))
        {
            Console.WriteLine("Restarting Day2eEditor...");
            Process.Start(new ProcessStartInfo
            {
                FileName = mainAppExe,
                UseShellExecute = true
            });
        }
        else
        {
            Console.WriteLine($"{mainAppExe} not found.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    public static void ExtractToDirectory(ZipArchive archive, string destinationDirectoryName, bool overwrite)
    {
        if (!overwrite)
        {
            archive.ExtractToDirectory(destinationDirectoryName);
            return;
        }

        // The trailing separator stops "C:\App" also matching "C:\AppX".
        string destinationDirectoryFullPath = Path.TrimEndingDirectorySeparator(Directory.CreateDirectory(destinationDirectoryName).FullName) + Path.DirectorySeparatorChar;

        foreach (ZipArchiveEntry file in archive.Entries)
        {
            if (file.Name == "Updater.exe" || file.Name == "Updater.dll") continue;
            string completeFileName = Path.GetFullPath(Path.Combine(destinationDirectoryFullPath, file.FullName));
            Console.WriteLine("Extracting : " + completeFileName);
            if (!completeFileName.StartsWith(destinationDirectoryFullPath, StringComparison.OrdinalIgnoreCase))
            {
                throw new IOException("Trying to extract file outside of destination directory");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(completeFileName)!);
            if (file.Name == "")
                continue;
            file.ExtractToFile(completeFileName, true);
        }
    }
}

