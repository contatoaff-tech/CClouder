using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CClouder.Services.Interfaces;

namespace CClouder.Services.Implementations
{
    public sealed class FileAnalysisService : IFileAnalysisService
    {
        public async Task<(string path, ulong totalSize, List<(string name, string path, ulong size, int fileCount)> folders)> AnalyzeDiskAsync(
            string path,
            CancellationToken ct = default)
        {
            await Task.Yield();
            if (!Directory.Exists(path)) return (path, 0, new());

            var dirs = Directory.GetDirectories(path);
            var bag = new System.Collections.Concurrent.ConcurrentBag<(string name, string path, ulong size, int files)>();

            await Parallel.ForEachAsync(dirs, ct, async (dir, _) =>
            {
                ulong size = 0; int files = 0;
                Walk(dir, ct, ref size, ref files);
                if (size > 0) bag.Add((Path.GetFileName(dir), dir, size, files));
            });

            var folders = bag.OrderByDescending(f => f.size).Take(20).ToList();
            ulong total = (ulong)folders.Sum(f => (long)f.size);
            return (path, total, folders);
        }

        private void Walk(string dir, CancellationToken ct, ref ulong size, ref int files)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                foreach (var f in Directory.GetFiles(dir))
                {
                    ct.ThrowIfCancellationRequested();
                    var fi = new FileInfo(f);
                    if ((fi.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                    size += (ulong)fi.Length; files++;
                }
                foreach (var d in Directory.GetDirectories(dir))
                {
                    ct.ThrowIfCancellationRequested();
                    if ((File.GetAttributes(d) & FileAttributes.ReparsePoint) != 0) continue;
                    Walk(d, ct, ref size, ref files);
                }
            }
            catch { }
        }
    }
}