using Interview.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace Interview.WebApi.Contracts;

public class RecordingUploadRequest
{
    public IFormFile? File { get; set; }               // multipart named "file"
    public RecordingType Type { get; set; }            // 1=Audio, 2=ScreenWithAudio
    public Guid? InterviewId { get; set; }             // optional
    public int? DurationSeconds { get; set; }          // optional
}
