using Interview.Application.Common;
using Interview.Application.Questions.Dto;

namespace Interview.Application.Questions.Abstractions;

public interface IQuestionService
{
    Task<QuestionDto?> GetAsync(Guid id, CancellationToken ct);
    Task<PagedResult<QuestionDto>> SearchAsync(PagedRequest request, CancellationToken ct);
    Task<QuestionDto> CreateAsync(CreateQuestionRequest request, CancellationToken ct);
    Task<bool> UpdateAsync(Guid id, UpdateQuestionRequest request, CancellationToken ct);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct);
}
