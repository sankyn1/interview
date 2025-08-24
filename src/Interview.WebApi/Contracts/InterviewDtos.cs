using Interview.Domain.Entities;

namespace Interview.WebApi.Contracts;

public record CreateInterviewRequest(
    string Title,
    string CandidateName,
    string CandidateEmail,
    string TechnologiesCsv,
    int ExperienceYears,
    DateTime StartsUtc,
    int DurationMinutes,
    Guid? InterviewerUserId);

public record InterviewSummary(Guid Id, string Title, string CandidateName, DateTime StartsUtc, int DurationMinutes, InterviewStatus Status);
public record InviteResponse(string GuestUrl);
