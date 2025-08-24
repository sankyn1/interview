namespace Interview.Domain.Entities;

public enum InterviewStatus { Draft = 0, Scheduled = 1, Completed = 2, Cancelled = 3 }
public enum InterviewRole { HR = 1, Interviewer = 2, Candidate = 3 }

public class Interview
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string CandidateName { get; set; } = "";
    public string CandidateEmail { get; set; } = "";
    public string TechnologiesCsv { get; set; } = "";     // e.g. ".NET,SQL,React"
    public int ExperienceYears { get; set; }
    public DateTime StartsUtc { get; set; }
    public int DurationMinutes { get; set; }
    public InterviewStatus Status { get; set; } = InterviewStatus.Scheduled;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public ICollection<InterviewParticipant> Participants { get; set; } = new List<InterviewParticipant>();
}

public class InterviewParticipant
{
    public Guid Id { get; set; }
    public Guid InterviewId { get; set; }
    public Interview Interview { get; set; } = default!;
    public Guid? UserId { get; set; }                     // for HR/Interviewer users
    public string? DisplayName { get; set; }              // for candidate
    public string? Email { get; set; }                    // for candidate
    public InterviewRole Role { get; set; }
}
