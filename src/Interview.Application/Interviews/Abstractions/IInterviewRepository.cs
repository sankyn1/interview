using Interview.Domain.Entities;

namespace Interview.Application.Interviews.Abstractions;

public interface IInterviewRepository
{
    Task<Interview.Domain.Entities.Interview?> GetAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Interview.Domain.Entities.Interview>> ListAsync(CancellationToken ct);
    Task AddAsync(Interview.Domain.Entities.Interview entity, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
