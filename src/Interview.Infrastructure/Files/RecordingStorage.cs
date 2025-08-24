using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Interview.Infrastructure.Files;

public class RecordingStorageOptions
{
    public string StoragePath { get; set; } = "App_Data/recordings";
    public int MaxSizeMb { get; set; } = 500; // hard limit
}

public interface IRecordingStorage
{
    Task<string> SaveAsync(Stream content, string fileName, string contentType, long contentLength, CancellationToken ct);
}

public class RecordingStorage : IRecordingStorage
{
    private readonly RecordingStorageOptions _opt;
    private readonly ILogger<RecordingStorage> _log;

    public RecordingStorage(IOptions<RecordingStorageOptions> opt, ILogger<RecordingStorage> log)
    { _opt = opt.Value; _log = log; }

    public async Task<string> SaveAsync(Stream content, string fileName, string contentType, long contentLength, CancellationToken ct)
    {
        var maxBytes = (long)_opt.MaxSizeMb * 1024 * 1024;
        if (contentLength > 0 && contentLength > maxBytes)
            throw new InvalidOperationException($"File too large. Max is {_opt.MaxSizeMb} MB.");

        var baseDir = Path.GetFullPath(_opt.StoragePath);
        Directory.CreateDirectory(baseDir);

        var safeName = Path.GetFileName(fileName);
        var id = $"{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}-{safeName}";
        var fullPath = Path.Combine(baseDir, id);

        using (var fs = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
        {
            await content.CopyToAsync(fs, ct);
        }

        _log.LogInformation("Saved recording {File} ({ContentType}) size={Size}", fullPath, contentType, contentLength);
        return fullPath;
    }
}
