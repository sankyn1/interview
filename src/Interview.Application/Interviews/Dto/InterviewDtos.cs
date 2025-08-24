using Interview.Domain.Entities;

namespace Interview.Application.Interviews.Dto;

public record CreateInterviewRequest(
    string Title,
    string CandidateName,
    string CandidateEmail,
    string TechnologiesCsv,
    int ExperienceYears,
    DateTime StartsUtc,
    int DurationMinutes,
    Guid? InterviewerUserId);

public record InterviewSummaryDto(Guid Id, string Title, string CandidateName, DateTime StartsUtc, int DurationMinutes, InterviewStatus Status);
public record InviteResponseDto(string GuestUrl);
