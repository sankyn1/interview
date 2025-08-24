using Interview.Application.Common;
using Interview.Application.Questions.Abstractions;
using Interview.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Interview.Infrastructure.Persistence.Repositories;

public class QuestionRepository : IQuestionRepository
{
    private readonly InterviewDbContext _db;

    public QuestionRepository(InterviewDbContext db) => _db = db;

    public Task<Question?> GetByIdAsync(Guid id, CancellationToken ct) =>
        _db.Questions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<(IReadOnlyList<Question> Items, long Total)> SearchAsync(PagedRequest req, CancellationToken ct)
    {
        var q = _db.Questions.AsNoTracking().Where(x => x.IsActive);

        if (!string.IsNullOrWhiteSpace(req.Technology))
            q = q.Where(x => x.Technology == req.Technology);

        if (req.Difficulty.HasValue)
            q = q.Where(x => (int)x.Difficulty == req.Difficulty);

        if (!string.IsNullOrWhiteSpace(req.Search))
        {
            var s = req.Search.ToLower();
            q = q.Where(x => x.Text.ToLower().Contains(s) || x.Answer.ToLower().Contains(s));
        }

        // Sorting
        var sortBy = (req.SortBy ?? "createdUtc").ToLower();
        var sortDir = (req.SortDir ?? "desc").ToLower();
        q = (sortBy, sortDir) switch
        {
            ("technology", "asc") => q.OrderBy(x => x.Technology).ThenByDescending(x => x.CreatedUtc),
            ("technology", "desc") => q.OrderByDescending(x => x.Technology).ThenByDescending(x => x.CreatedUtc),

            ("difficulty", "asc") => q.OrderBy(x => x.Difficulty).ThenByDescending(x => x.CreatedUtc),
            ("difficulty", "desc") => q.OrderByDescending(x => x.Difficulty).ThenByDescending(x => x.CreatedUtc),

            ("createdutc", "asc") => q.OrderBy(x => x.CreatedUtc),
            _ => q.OrderByDescending(x => x.CreatedUtc),
        };

        var total = await q.LongCountAsync(ct);
        var items = await q.Skip((req.PageNumber - 1) * req.PageSize)
                           .Take(req.PageSize)
                           .ToListAsync(ct);
        return (items, total);
    }

    public async Task AddAsync(Question entity, CancellationToken ct)
    {
        _db.Questions.Add(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Question entity, CancellationToken ct)
    {
        _db.Questions.Update(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Question entity, CancellationToken ct)
    {
        _db.Questions.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct) =>
        _db.Questions.AnyAsync(q => q.Id == id, ct);
}
