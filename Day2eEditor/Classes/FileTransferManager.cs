using FluentFTP;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Day2eEditor
{
    public sealed class FileTransferManager : IFileTransferService
    {
        // -----------------------------
        // PUBLIC API
        // -----------------------------

        public bool TestConnection(ProjectServerSettings settings)
        {
            return settings.Protocol switch
            {
                TransferProtocol.Sftp => TestSftp(settings),
                TransferProtocol.Ftp or TransferProtocol.Ftps => TestFtp(settings),
                _ => false
            };
        }
        public List<RemoteItem> ListDirectory(ProjectServerSettings settings, string path)
        {
            return settings.Protocol switch
            {
                TransferProtocol.Sftp => ListSftp(settings, path),
                TransferProtocol.Ftp or TransferProtocol.Ftps => ListFtp(settings, path),
                _ => new List<RemoteItem>()
            };
        }
        private List<RemoteItem> ListSftp(ProjectServerSettings s,string path)
        {
            using var client = CreateSftp(s);

            client.Connect();

            var items = client
                .ListDirectory(path)
                .Where(x => x.Name != "." && x.Name != "..")
                .Select(x => new RemoteItem
                {
                    Name = x.Name,
                    FullPath = x.FullName,
                    IsDirectory = x.IsDirectory,
                    Size = x.Attributes.Size,
                    Modified = x.LastWriteTime
                })
                .ToList();

            client.Disconnect();

            return items;
        }
        private List<RemoteItem> ListFtp(ProjectServerSettings s, string path)
        {
            using var client = CreateFtp(s);

            client.Connect();

            // Paths are absolute, as with SFTP. Callers already include RootPath, so prefixing it here doubled it.
            var items = client
                .GetListing(path.Replace("\\", "/"))
                .Select(x => new RemoteItem
                {
                    Name = x.Name,
                    FullPath = x.FullName,
                    IsDirectory = x.Type == FtpObjectType.Directory,
                    Size = x.Size,
                    Modified = x.Modified
                })
                .ToList();

            client.Disconnect();

            return items;
        }
        public RemoteItem? GetFileInfo(ProjectServerSettings settings, string remotePath)
        {
            remotePath = remotePath.Replace("\\", "/");
            switch (settings.Protocol)
            {
                case TransferProtocol.Sftp:
                    {
                        using var client = CreateSftp(settings);
                        client.Connect();
                        try
                        {
                            if (!client.Exists(remotePath))
                                return null;

                            var attrs = client.GetAttributes(remotePath);
                            if (attrs.IsDirectory)
                                return null;

                            return new RemoteItem
                            {
                                Name = Path.GetFileName(remotePath),
                                FullPath = remotePath,
                                Size = attrs.Size,
                                Modified = attrs.LastWriteTimeUtc
                            };
                        }
                        finally
                        {
                            client.Disconnect();
                        }
                    }

                case TransferProtocol.Ftp:
                case TransferProtocol.Ftps:
                    {
                        using var client = CreateFtp(settings);
                        client.Connect();
                        try
                        {
                            if (!client.FileExists(remotePath))
                                return null;

                            return new RemoteItem
                            {
                                Name = Path.GetFileName(remotePath),
                                FullPath = remotePath,
                                Size = client.GetFileSize(remotePath),
                                // Same conversion as the listing, so times compare the same way
                                Modified = client.GetModifiedTime(remotePath).ToUniversalTime()
                            };
                        }
                        finally
                        {
                            client.Disconnect();
                        }
                    }
            }

            return null;
        }
        public void Upload(ProjectServerSettings settings, string localPath, string remotePath)
        {
            switch (settings.Protocol)
            {
                case TransferProtocol.Sftp:
                    UploadSftp(settings, localPath, remotePath);
                    break;

                case TransferProtocol.Ftp:
                case TransferProtocol.Ftps:
                    UploadFtp(settings, localPath, remotePath);
                    break;
            }
        }
        public void Download(ProjectServerSettings settings, string remotePath, string localPath)
        {
            Console.WriteLine($"Downloading: {Path.GetFileName(remotePath)}");
            switch (settings.Protocol)
            {
                case TransferProtocol.Sftp:
                    DownloadSftp(settings, remotePath, localPath);
                    break;

                case TransferProtocol.Ftp:
                case TransferProtocol.Ftps:
                    DownloadFtp(settings, remotePath, localPath);
                    break;
            }
        }
        // Folders and file types that are never downloaded or synced: logs, caches, tool storage,
        // and the mission's storage_* persistence (player database and world .bin files). Those change
        // all the time while the server runs, and uploading an old local copy would undo a wipe.
        private static readonly string[] ExcludedFolders =
        {
            ".git",
            "@GameLabsStorage",
            "@Logging",
            "BattlEye",
            "CommunityOnlineTools",
            "DataCache",
            "EventManagerLog",
            "PermissionsFramework",
            "WebApiLog",
            "backup",
        };
        private static readonly string[] ExcludedExtensions =
        {
            ".log",
            ".adm",
            ".rpt"
        };
        private static bool IsExcludedFolder(string name)
        {
            return ExcludedFolders.Contains(name, StringComparer.OrdinalIgnoreCase)
                || name.StartsWith("storage_", StringComparison.OrdinalIgnoreCase);
        }
        private static bool IsExcludedFile(string name)
        {
            return ExcludedExtensions.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase);
        }
        // checknewer is not used: a download always fetches every file
        public void DownloadDirectory(ProjectServerSettings settings, string remoteRoot, string localRoot, bool checknewer = false)
        {
            switch (settings.Protocol)
            {
                case TransferProtocol.Sftp:
                    DownloadDirectorySftp(settings, remoteRoot, localRoot);
                    break;

                case TransferProtocol.Ftp:
                case TransferProtocol.Ftps:
                    DownloadDirectoryFtp(settings, remoteRoot, localRoot);
                    break;
            }
        }
        public void Delete(ProjectServerSettings settings, string remotePath)
        {
            switch (settings.Protocol)
            {
                case TransferProtocol.Sftp:
                    DeleteSftp(settings, remotePath);
                    break;

                case TransferProtocol.Ftp:
                case TransferProtocol.Ftps:
                    DeleteFtp(settings, remotePath);
                    break;
            }
        }
        public List<SyncItem> CheckForChanges(ProjectServerSettings settings, string remoteRoot, string localRoot)
        {
            var localFiles = GetLocalFiles(localRoot)
                .Where(x => !IsExcluded(x.Key))
                .ToDictionary(x => x.Key, x => x.Value, StringComparer.OrdinalIgnoreCase);

            // Excluded folders are skipped while listing, so they are never searched
            var remoteFiles = GetRemoteFiles(settings, remoteRoot)
                .Where(x => !IsExcluded(x.Key))
                .ToDictionary(x => x.Key, x => x.Value, StringComparer.OrdinalIgnoreCase);

            var results = new List<SyncItem>();

            var allPaths = localFiles.Keys
                .Union(remoteFiles.Keys)
                .ToList();

            foreach (var relativePath in allPaths)
            {
                bool hasLocal = localFiles.TryGetValue(relativePath, out var local);
                bool hasRemote = remoteFiles.TryGetValue(relativePath, out var remote);

                if (hasLocal && !hasRemote)
                {
                    results.Add(new SyncItem
                    {
                        RelativePath = relativePath,
                        LocalPath = local.FullPath,
                        LocalModified = local.Modified,
                        Action = PendingServerAction.Upload
                    });

                    continue;
                }

                if (!hasLocal && hasRemote)
                {
                    results.Add(new SyncItem
                    {
                        RelativePath = relativePath,
                        // Where the file will be downloaded to; it doesn't exist locally yet
                        LocalPath = Path.Combine(localRoot, relativePath),
                        RemotePath = remote.FullPath,
                        RemoteModified = remote.Modified,
                        Action = PendingServerAction.Download
                    });

                    continue;
                }

                var localTime = local.Modified;
                var remoteTime = remote.Modified;

                // 2 second tolerance for FTP timestamp differences
                var diff = (localTime - remoteTime).Duration();

                if (diff < TimeSpan.FromSeconds(2))
                    continue;

                if (localTime > remoteTime)
                {
                    results.Add(new SyncItem
                    {
                        RelativePath = relativePath,
                        LocalPath = local.FullPath,
                        RemotePath = remote.FullPath,
                        LocalModified = localTime,
                        RemoteModified = remoteTime,
                        Action = PendingServerAction.Upload
                    });
                }
                else
                {
                    results.Add(new SyncItem
                    {
                        RelativePath = relativePath,
                        LocalPath = local.FullPath,
                        RemotePath = remote.FullPath,
                        LocalModified = localTime,
                        RemoteModified = remoteTime,
                        Action = PendingServerAction.Download
                    });
                }
            }

            return results;
        }
        private static bool IsExcluded(string relativePath)
        {
            if (IsExcludedFile(relativePath))
                return true;

            var parts = relativePath.Split(
                new[] { '\\', '/' },
                StringSplitOptions.RemoveEmptyEntries);

            // The last part is the file name; only the folders above it are checked
            return parts.Take(parts.Length - 1).Any(IsExcludedFolder);
        }
        private Dictionary<string, SingleFileInfo> GetLocalFiles(string root)
        {
            return Directory
                .EnumerateFiles(root, "*.*", SearchOption.AllDirectories)
                .Select(f => new FileInfo(f))
                .ToDictionary(
                    fi => Path.GetRelativePath(root, fi.FullName),
                    fi => new SingleFileInfo
                    {
                        FullPath = fi.FullName,
                        Size = fi.Length,
                        Modified = fi.LastWriteTimeUtc
                    },
                    StringComparer.OrdinalIgnoreCase);
        }
        private Dictionary<string, SingleFileInfo> GetRemoteFiles(ProjectServerSettings settings, string remoteRoot)
        {
            var files = new Dictionary<string, SingleFileInfo>(StringComparer.OrdinalIgnoreCase);

            // One connection for the whole folder tree, rather than a new login for every folder
            switch (settings.Protocol)
            {
                case TransferProtocol.Sftp:
                    {
                        using var client = CreateSftp(settings);
                        client.Connect();
                        GetRemoteFilesRecursive(remoteRoot, remoteRoot, files, path => client
                            .ListDirectory(path)
                            .Where(x => x.Name != "." && x.Name != "..")
                            .Select(x => new RemoteItem { Name = x.Name, FullPath = x.FullName, IsDirectory = x.IsDirectory, Size = x.Attributes.Size, Modified = x.LastWriteTime }));
                        client.Disconnect();
                        break;
                    }
                case TransferProtocol.Ftp:
                case TransferProtocol.Ftps:
                    {
                        using var client = CreateFtp(settings);
                        client.Connect();
                        GetRemoteFilesRecursive(remoteRoot, remoteRoot, files, path => client
                            .GetListing(path.Replace("\\", "/"))
                            .Where(x => x.Type == FtpObjectType.Directory || x.Type == FtpObjectType.File)
                            .Select(x => new RemoteItem { Name = x.Name, FullPath = x.FullName, IsDirectory = x.Type == FtpObjectType.Directory, Size = x.Size, Modified = x.Modified }));
                        client.Disconnect();
                        break;
                    }
            }

            return files;
        }
        private static void GetRemoteFilesRecursive(
            string rootPath,
            string currentPath,
            Dictionary<string, SingleFileInfo> files,
            Func<string, IEnumerable<RemoteItem>> list)
        {
            foreach (var item in list(currentPath).ToList())
            {
                if (item.IsDirectory)
                {
                    if (IsExcludedFolder(item.Name))
                        continue;
                    GetRemoteFilesRecursive(rootPath, item.FullPath, files, list);
                }
                else
                {
                    string relativePath = item.FullPath
                        .Substring(rootPath.Length)
                        .TrimStart('/', '\\')
                        .Replace('/', '\\');

                    Console.WriteLine($"Checking remote File: {item.FullPath}");
                    files[relativePath] = new SingleFileInfo
                    {
                        FullPath = item.FullPath,
                        Size = item.Size,
                        Modified = item.Modified.ToUniversalTime()
                    };
                }
            }
        }
        // -----------------------------
        // SFTP
        // -----------------------------

        private SftpClient CreateSftp(ProjectServerSettings s)
        {
            return new SftpClient(
                s.Host,
                s.Port,
                s.Username,
                Decrypt(s.EncryptedPassword)
            );
        }
        private bool TestSftp(ProjectServerSettings s)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                using var client = CreateSftp(s);
                client.Connect();

                bool ok = client.IsConnected;

                client.Disconnect();
                Cursor.Current = Cursors.Default;
                return ok;
            }
            catch
            {
                Cursor.Current = Cursors.Default;
                return false;
            }
        }
        private void UploadSftp(ProjectServerSettings s, string local, string remote)
        {
            using var client = CreateSftp(s);

            client.Connect();

            string? remoteDir = Path.GetDirectoryName(remote)
                ?.Replace("\\", "/");

            if (!string.IsNullOrWhiteSpace(remoteDir))
            {
                EnsureSftpDirectoryExists(client, remoteDir);
            }
            var localModified = File.GetLastWriteTimeUtc(local);
            using var fs = File.OpenRead(local);

            ulong totalBytes = (ulong)fs.Length;
            int lastReported = -1;

            Console.WriteLine($"Uploading: {Path.GetFileName(local)}");

            client.UploadFile(
                fs,
                remote,
                uploaded =>
                {
                    if (totalBytes == 0)
                        return;

                    int percent = (int)(uploaded * 100 / totalBytes);

                    if (percent >= lastReported + 5)
                    {
                        lastReported = percent;
                        Console.WriteLine($"  {percent}%");
                    }
                });

            var attrs = client.GetAttributes(remote);
            attrs.LastWriteTimeUtc = localModified;
            client.SetAttributes(remote, attrs);

            Console.WriteLine("  100%");
            Console.WriteLine("Upload complete.");

            client.Disconnect();
        }
        private void DownloadSftp(ProjectServerSettings s, string remote, string local)
        {
            using var client = CreateSftp(s);

            client.Connect();

            var attrs = client.GetAttributes(remote);
            ulong totalBytes = (ulong)attrs.Size;
            int lastReported = -1;

            Console.WriteLine($"Downloading: {Path.GetFileName(remote)}");

            string? localDir = Path.GetDirectoryName(local);
            if (!string.IsNullOrEmpty(localDir))
                Directory.CreateDirectory(localDir);

            // Download to a temp file and only replace the local file once the download succeeded,
            // so a failed transfer doesn't leave an empty file behind
            string tempFile = local + ".download";
            try
            {
                using (var fs = File.Create(tempFile))
                {
                    client.DownloadFile(
                        remote,
                        fs,
                        downloaded =>
                        {
                            if (totalBytes == 0)
                                return;

                            int percent = (int)(downloaded * 100 / totalBytes);

                            if (percent >= lastReported + 5)
                            {
                                lastReported = percent;
                                Console.WriteLine($"  {percent}%");
                            }
                        });
                }

                File.Move(tempFile, local, overwrite: true);
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
            File.SetLastWriteTimeUtc(local, attrs.LastWriteTimeUtc);

            Console.WriteLine("  100%");
            Console.WriteLine("Download complete.");

            client.Disconnect();
        }
        private void DownloadDirectorySftp(ProjectServerSettings s, string remoteRoot, string localRoot)
        {
            using var client = CreateSftp(s);

            client.Connect();

            DownloadSftpRecursive(client, remoteRoot, localRoot);

            client.Disconnect();
        }
        private void DownloadSftpRecursive(SftpClient client, string remotePath, string localPath)
        {
            Directory.CreateDirectory(localPath);

            var items = client.ListDirectory(remotePath);

            foreach (var item in items)
            {
                if (item.Name == "." || item.Name == "..")
                    continue;

                string localFilePath = Path.Combine(localPath, item.Name);
                string name = item.Name;
                if (item.IsDirectory)
                {
                    if (IsExcludedFolder(name))
                    {
                        continue;
                    }
                    DownloadSftpRecursive(client, item.FullName, localFilePath);
                }
                else
                {
                    if (IsExcludedFile(item.Name))
                    {
                        continue;
                    }

                    Console.WriteLine($"Downloading: {item.FullName}");

                    //Console.WriteLine(item.LastWriteTime);
                    //Console.WriteLine(item.LastWriteTimeUtc);

                    using (var fs = File.Create(localFilePath))
                    {
                        client.DownloadFile(item.FullName, fs);
                    }

                    File.SetLastWriteTimeUtc(localFilePath, item.LastWriteTimeUtc);

                    //Console.WriteLine(File.GetLastWriteTimeUtc(localFilePath));
                }
            }
        }
        private void DeleteSftp(ProjectServerSettings s, string remote)
        {
            using var client = CreateSftp(s);

            client.Connect();

            if (client.Exists(remote))
                client.DeleteFile(remote);

            client.Disconnect();
        }
        private void EnsureSftpDirectoryExists(SftpClient client, string path)
        {
            path = path.Replace("\\", "/");

            string[] parts = path.Split(
                '/',
                StringSplitOptions.RemoveEmptyEntries);

            string current = "";

            foreach (string part in parts)
            {
                current += "/" + part;

                if (!client.Exists(current))
                {
                    client.CreateDirectory(current);
                }
            }
        }
        // -----------------------------
        // FTP / FTPS
        // -----------------------------
        private FtpClient CreateFtp(ProjectServerSettings s)
        {
            var client = new FtpClient(s.Host, s.Port)
            {
                Credentials = new System.Net.NetworkCredential(
                    s.Username,
                    Decrypt(s.EncryptedPassword)
                )
            };

            if (s.Protocol == TransferProtocol.Ftps)
            {
                client.Config.EncryptionMode = FtpEncryptionMode.Explicit;
                client.Config.ValidateAnyCertificate = true;
            }

            client.Config.DataConnectionType = s.PassiveMode
                ? FtpDataConnectionType.PASV
                : FtpDataConnectionType.PORT;

            return client;
        }
        private bool TestFtp(ProjectServerSettings s)
        {
            try
            {
                using var client = CreateFtp(s);
                client.Connect();

                bool ok = client.IsConnected;

                client.Disconnect();
                return ok;
            }
            catch
            {
                return false;
            }
        }
        private void UploadFtp(ProjectServerSettings s, string local, string remote)
        {
            using var client = CreateFtp(s);

            client.Connect();

            // Ensure remote folder exists
            string? remoteDir = Path.GetDirectoryName(remote)
                ?.Replace("\\", "/");

            if (!string.IsNullOrWhiteSpace(remoteDir))
            {
                EnsureFtpDirectoryExists(client, remoteDir);
            }

            int lastReported = -1;

            Console.WriteLine($"Uploading: {Path.GetFileName(local)}");
            var localModified = File.GetLastWriteTimeUtc(local);
            client.UploadFile(
                local,
                remote,
                FtpRemoteExists.Overwrite,
                false,
                FtpVerify.None,
                progress =>
                {
                    int percent = (int)progress.Progress;

                    if (percent >= lastReported + 5)
                    {
                        lastReported = percent;
                        Console.WriteLine($"  {percent}%");
                    }
                });
            client.SetModifiedTime(remote, localModified);

            Console.WriteLine("Upload complete.");

            client.Disconnect();
        }
        private void DownloadFtp(ProjectServerSettings s, string remote, string local)
        {
            using var client = CreateFtp(s);
            client.Connect();

            int lastReported = -1;

            Console.WriteLine($"Downloading: {Path.GetFileName(remote)}");

            // Same as SFTP: only replace the local file once the download succeeded
            string tempFile = local + ".download";
            try
            {
                var status = client.DownloadFile(
                    tempFile,
                    remote,
                    FtpLocalExists.Overwrite,
                    FtpVerify.None,
                    progress =>
                    {
                        int percent = (int)progress.Progress;

                        if (percent >= lastReported + 5)
                        {
                            lastReported = percent;
                            Console.WriteLine($"  {percent}%");
                        }
                    });

                if (status != FtpStatus.Success)
                    throw new IOException($"Download of {remote} failed ({status}).");

                File.Move(tempFile, local, overwrite: true);

                // Give the local copy the server's time, as SFTP does; otherwise it looks newer
                // than the server and the next change check offers to upload it again
                var remoteModified = client.GetModifiedTime(remote);
                if (remoteModified != DateTime.MinValue)
                    File.SetLastWriteTimeUtc(local, remoteModified.ToUniversalTime());
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }

            Console.WriteLine("Download complete.");

            client.Disconnect();
        }
        private void DownloadDirectoryFtp(ProjectServerSettings s, string remoteRoot, string localRoot)
        {
            using var client = CreateFtp(s);

            client.Connect();

            DownloadFtpRecursive(client, remoteRoot, localRoot);

            client.Disconnect();
        }
        private void DownloadFtpRecursive(FtpClient client, string remotePath, string localPath)
        {
            Directory.CreateDirectory(localPath);

            var listing = client.GetListing(remotePath);

            foreach (var item in listing)
            {
                string localFilePath = Path.Combine(localPath, item.Name);
                string name = item.Name;
                if (item.Type == FtpObjectType.Directory)
                {
                    if (IsExcludedFolder(name))
                    {
                        continue;
                    }
                    DownloadFtpRecursive(client, item.FullName, localFilePath);
                }
                else if (item.Type == FtpObjectType.File)
                {
                    if (IsExcludedFile(item.Name))
                    {
                        continue;
                    }

                    Console.WriteLine($"Downloading: {item.FullName}");

                    // Stop on a failed file, as SFTP does; otherwise "Download all" would replace the
                    // local folders with a copy that is missing it
                    var status = client.DownloadFile(localFilePath, item.FullName, FtpLocalExists.Overwrite);
                    if (status == FtpStatus.Failed)
                        throw new IOException($"Download of {item.FullName} failed.");
                    File.SetLastWriteTimeUtc(localFilePath, item.Modified.ToUniversalTime());
                }
            }
        }
        private void DeleteFtp(ProjectServerSettings s, string remote)
        {
            using var client = CreateFtp(s);

            client.Connect();

            if (client.FileExists(remote))
                client.DeleteFile(remote);

            client.Disconnect();
        }
        private void EnsureFtpDirectoryExists(FtpClient client, string remotePath)
        {
            // remotePath is already the folder the file goes in, so create it as it is (with any missing parents)
            string dir = remotePath.Replace("\\", "/");
            if (string.IsNullOrWhiteSpace(dir) || dir == "/")
                return;

            client.CreateDirectory(dir, true);
        }
        // -----------------------------
        // Decrypt password
        // -----------------------------
        private string Decrypt(string value)
        {
            return Helper.DecryptPassword(value);
        }


    }
}
