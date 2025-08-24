using Interview.Mvc.Models.Questions;

namespace Interview.Mvc.Services;

public interface IQuestionsApiClient
{
    Task<PagedResult<QuestionDto>> SearchAsync(PagedRequest request, CancellationToken ct);
    Task<QuestionDto?> GetAsync(Guid id, CancellationToken ct);
    Task<QuestionDto> CreateAsync(CreateQuestionRequest request, CancellationToken ct);
    Task UpdateAsync(Guid id, UpdateQuestionRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
