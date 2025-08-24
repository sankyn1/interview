namespace Interview.Domain.Entities;

public enum RecordingType { Audio = 1, ScreenWithAudio = 2 }
public enum TranscriptionStatus { None = 0, Pending = 1, Completed = 2, Failed = 3 }

public class Recording
{
    public Guid Id { get; set; }
    public Guid CreatedByUserId { get; set; }
    public Guid? InterviewId { get; set; } // optional until scheduling lands
    public RecordingType Type { get; set; }
    public string FilePath { get; set; } = "";      // server path
    public string ContentType { get; set; } = "";   // e.g., video/webm; codecs=opus
    public long SizeBytes { get; set; }
    public int? DurationSeconds { get; set; }
    public TranscriptionStatus TranscriptionStatus { get; set; } = TranscriptionStatus.None;
    public string? TranscriptText { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
