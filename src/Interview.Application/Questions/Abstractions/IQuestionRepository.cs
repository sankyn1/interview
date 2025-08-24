using Interview.Application.Common;
using Interview.Domain.Entities;

namespace Interview.Application.Questions.Abstractions;

public interface IQuestionRepository
{
    Task<Question?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<(IReadOnlyList<Question> Items, long Total)> SearchAsync(PagedRequest req, CancellationToken ct);
    Task AddAsync(Question entity, CancellationToken ct);
    Task UpdateAsync(Question entity, CancellationToken ct);
    Task DeleteAsync(Question entity, CancellationToken ct);
    Task<bool> ExistsAsync(Guid id, CancellationToken ct);
}
