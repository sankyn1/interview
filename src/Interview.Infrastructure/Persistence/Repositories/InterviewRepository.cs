using Interview.Application.Interviews.Abstractions;
using Interview.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Interview.Infrastructure.Persistence.Repositories;

public class InterviewRepository : IInterviewRepository
{
    private readonly InterviewDbContext _db;
    public InterviewRepository(InterviewDbContext db) => _db = db;

    public Task<Interview.Domain.Entities.Interview?> GetAsync(Guid id, CancellationToken ct) =>
        _db.Interviews.Include(i => i.Participants).FirstOrDefaultAsync(i => i.Id == id, ct);

    public async Task<IReadOnlyList<Interview.Domain.Entities.Interview>> ListAsync(CancellationToken ct) =>
        await _db.Interviews.AsNoTracking().OrderByDescending(x => x.StartsUtc).ToListAsync(ct);

    public async Task AddAsync(Interview.Domain.Entities.Interview entity, CancellationToken ct) =>
        await _db.Interviews.AddAsync(entity, ct);

    public Task SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
}
