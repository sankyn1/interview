using Interview.Application.Interviews.Dto;
using Interview.Domain.Entities;

namespace Interview.Application.Interviews.Abstractions;

public interface IInterviewService
{
    Task<InterviewSummaryDto> CreateAsync(CreateInterviewRequest req, CancellationToken ct);
    Task<Interview.Domain.Entities.Interview?> GetAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<InterviewSummaryDto>> ListAsync(CancellationToken ct);
    Task<InviteResponseDto> InviteAsync(Guid id, CancellationToken ct);
}
