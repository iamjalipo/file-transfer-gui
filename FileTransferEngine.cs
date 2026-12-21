namespace Win95Copy;

internal readonly record struct TransferProgress(
    string CurrentFileName,
    string SourceLabel,
    string DestLabel,
    int Percent);

internal enum OverwriteChoice
{
    Yes,
    YesToAll,
    No,
    NoToAll,
    Cancel
}

internal sealed class FileTransferEngine
{
    private const int BufferSize = 128 * 1024;

    private readonly TransferMode _mode;
    private readonly string[] _sources;
    private readonly string _destinationRoot;
    private readonly Action<TransferProgress> _onProgress;
    private readonly Func<string, string, OverwriteChoice> _onOverwrite;

    private bool _yesToAll;
    private bool _noToAll;

    public FileTransferEngine(
        TransferMode mode,
        string[] sources,
        string destinationRoot,
        Action<TransferProgress> onProgress,
        Func<string, string, OverwriteChoice> onOverwrite)
    {
        _mode = mode;
        _sources = sources;
        _destinationRoot = destinationRoot;
        _onProgress = onProgress;
        _onOverwrite = onOverwrite;
    }

    public Task RunAsync(CancellationToken ct)
    {
        return Task.Run(() => Execute(ct), ct);
    }

    private void Execute(CancellationToken ct)
    {
        Directory.CreateDirectory(_destinationRoot);

        var items = new List<(string SourcePath, string DestPath, long Size)>();
        var dirsToDeleteAfterMove = new List<string>();
        long totalBytes = 0;

        foreach (string rawSource in _sources)
        {
            ct.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(rawSource)) continue;

            string source = Path.GetFullPath(rawSource);
            if (Directory.Exists(source))
            {
                string folderName = Path.GetFileName(source.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                string targetFolder = Path.Combine(_destinationRoot, folderName);
                Directory.CreateDirectory(targetFolder);

                foreach (string subDir in Directory.EnumerateDirectories(source, "*", SearchOption.AllDirectories))
                {
                    ct.ThrowIfCancellationRequested();
                    string rel = Path.GetRelativePath(source, subDir);
                    Directory.CreateDirectory(Path.Combine(targetFolder, rel));
                }

                foreach (string file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
                {
                    ct.ThrowIfCancellationRequested();
                    string rel = Path.GetRelativePath(source, file);
                    string dest = Path.Combine(targetFolder, rel);
                    long len = new FileInfo(file).Length;
                    items.Add((file, dest, len));
                    totalBytes += len;
                }

                if (_mode == TransferMode.Move)
                {
                    dirsToDeleteAfterMove.Add(source);
                }
            }
            else if (File.Exists(source))
            {
                string fileName = Path.GetFileName(source);
                string dest = Path.Combine(_destinationRoot, fileName);
                long len = new FileInfo(source).Length;
                items.Add((source, dest, len));
                totalBytes += len;
            }
        }

        if (items.Count == 0)
        {
            _onProgress(new TransferProgress("No files found.", "", GetShortFolderName(_destinationRoot), 100));
            return;
        }

        long totalCopied = 0;
        byte[] buffer = new byte[BufferSize];

        foreach (var (sourcePath, destPath, fileSize) in items)
        {
            ct.ThrowIfCancellationRequested();

            string fileName = Path.GetFileName(sourcePath);
            string srcLabel = GetShortFolderName(Path.GetDirectoryName(sourcePath));
            string dstLabel = GetShortFolderName(Path.GetDirectoryName(destPath));

            // Avoid copying a file onto itself
            if (string.Equals(Path.GetFullPath(sourcePath), Path.GetFullPath(destPath), StringComparison.OrdinalIgnoreCase))
            {
                totalCopied += fileSize;
                continue;
            }

            if (File.Exists(destPath))
            {
                if (_noToAll)
                {
                    totalCopied += fileSize;
                    continue;
                }
                if (!_yesToAll)
                {
                    OverwriteChoice choice = _onOverwrite(fileName, destPath);
                    switch (choice)
                    {
                        case OverwriteChoice.Yes:
                            break;
                        case OverwriteChoice.YesToAll:
                            _yesToAll = true;
                            break;
                        case OverwriteChoice.No:
                            totalCopied += fileSize;
                            continue;
                        case OverwriteChoice.NoToAll:
                            _noToAll = true;
                            totalCopied += fileSize;
                            continue;
                        case OverwriteChoice.Cancel:
                            throw new OperationCanceledException();
                    }
                }
            }

            string? destDir = Path.GetDirectoryName(destPath);
            if (!string.IsNullOrEmpty(destDir))
            {
                Directory.CreateDirectory(destDir);
            }

            int startPercent = ComputePercent(totalCopied, totalBytes);
            _onProgress(new TransferProgress(fileName, srcLabel, dstLabel, startPercent));

            bool completed = false;
            try
            {
                using (var srcStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize))
                using (var dstStream = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize))
                {
                    int read;
                    while ((read = srcStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        ct.ThrowIfCancellationRequested();
                        dstStream.Write(buffer, 0, read);
                        totalCopied += read;
                        int pct = ComputePercent(totalCopied, totalBytes);
                        _onProgress(new TransferProgress(fileName, srcLabel, dstLabel, pct));
                    }
                }

                // Preserve last write timestamp cleanly
                File.SetLastWriteTimeUtc(destPath, File.GetLastWriteTimeUtc(sourcePath));
                completed = true;
            }
            finally
            {
                if (!completed && File.Exists(destPath))
                {
                    try { File.Delete(destPath); } catch { /* ignore cleanup errors */ }
                }
            }

            if (_mode == TransferMode.Move && completed)
            {
                File.Delete(sourcePath);
            }
        }

        // Remove source folders only if empty after moving files
        if (_mode == TransferMode.Move)
        {
            foreach (string dir in dirsToDeleteAfterMove)
            {
                TryDeleteEmptyTree(dir);
            }
        }
    }

    private static int ComputePercent(long done, long total)
    {
        if (total <= 0) return 100;
        return (int)Math.Clamp(done * 100 / total, 0, 100);
    }

    private static string GetShortFolderName(string? dirPath)
    {
        if (string.IsNullOrWhiteSpace(dirPath)) return "";
        string trimmed = dirPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string name = Path.GetFileName(trimmed);
        return string.IsNullOrEmpty(name) ? dirPath : name;
    }

    private static void TryDeleteEmptyTree(string root)
    {
        try
        {
            if (!Directory.Exists(root)) return;
            foreach (string sub in Directory.GetDirectories(root))
            {
                TryDeleteEmptyTree(sub);
            }
            if (!Directory.EnumerateFileSystemEntries(root).Any())
            {
                Directory.Delete(root);
            }
        }
        catch
        {
            // Ignore non-empty or locked folders
        }
    }
}
