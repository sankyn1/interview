using Interview.Domain.Entities;
using Interview.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Interview.Infrastructure.Transcription;

public interface ITranscriptionService
{
    Task QueueAsync(Guid recordingId, CancellationToken ct);
}

public class TranscriptionService : ITranscriptionService
{
    private readonly InterviewDbContext _db;
    private readonly ILogger<TranscriptionService> _log;

    public TranscriptionService(InterviewDbContext db, ILogger<TranscriptionService> log)
    { _db = db; _log = log; }

    public async Task QueueAsync(Guid recordingId, CancellationToken ct)
    {
        var rec = await _db.Recordings.FirstOrDefaultAsync(x => x.Id == recordingId, ct);
        if (rec is null) return;

        rec.TranscriptionStatus = TranscriptionStatus.Pending;
        await _db.SaveChangesAsync(ct);

        // TODO: push to background worker/queue. For now, fake it:
        await Task.Delay(500, ct);
        rec.TranscriptionStatus = TranscriptionStatus.Completed;
        rec.TranscriptText = "Transcription stub: integrate real STT later (e.g., Whisper, Deepgram, Azure).";
        await _db.SaveChangesAsync(ct);

        _log.LogInformation("Transcription completed for {RecordingId}", recordingId);
    }
}
