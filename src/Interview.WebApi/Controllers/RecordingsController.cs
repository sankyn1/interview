using Interview.Domain.Entities;
using Interview.Infrastructure.Files;
using Interview.Infrastructure.Persistence;
using Interview.Infrastructure.Transcription;
using Interview.WebApi.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Interview.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
//[Authorize(Roles = "SuperAdmin,HR,Interviewer")]
public class RecordingsController : ControllerBase
{
    private readonly InterviewDbContext _db;
    private readonly IRecordingStorage _storage;
    private readonly ITranscriptionService _transcription;

    public RecordingsController(InterviewDbContext db, IRecordingStorage storage, ITranscriptionService transcription)
    { _db = db; _storage = storage; _transcription = transcription; }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(600_000_000)]
    public async Task<ActionResult<object>> Upload([FromForm] RecordingUploadRequest request, CancellationToken ct)
    {
        if (request.File is null || request.File.Length == 0)
            return BadRequest("No file.");

        var uidStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name);
        //if (!Guid.TryParse(uidStr, out var userId)) return Unauthorized();

        var path = await _storage.SaveAsync(request.File.OpenReadStream(), request.File.FileName,
                                            request.File.ContentType ?? "application/octet-stream",
                                            request.File.Length, ct);

        var rec = new Recording
        {
            Id = Guid.NewGuid(),
            CreatedByUserId = new Guid("cccd7b81-edc3-4175-82a0-0ee893607e86"),
            InterviewId = request.InterviewId,
            Type = request.Type,
            FilePath = path,
            ContentType = request.File.ContentType ?? "video/webm",
            SizeBytes = request.File.Length,
            DurationSeconds = request.DurationSeconds,
            TranscriptionStatus = TranscriptionStatus.None,
            CreatedUtc = DateTime.UtcNow
        };

        _db.Recordings.Add(rec);
        await _db.SaveChangesAsync(ct);

        _ = _transcription.QueueAsync(rec.Id, CancellationToken.None);

        return Created($"/api/recordings/{rec.Id}", new { rec.Id, rec.Type, rec.SizeBytes, rec.TranscriptionStatus });
    }
}
