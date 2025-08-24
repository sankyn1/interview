using System.Net.Http.Json;
using System.Web;
using Interview.Mvc.Models.Questions;

namespace Interview.Mvc.Services;

public class QuestionsApiClient(HttpClient http) : IQuestionsApiClient
{
    public async Task<PagedResult<QuestionDto>> SearchAsync(PagedRequest request, CancellationToken ct)
    {
        var query = HttpUtility.ParseQueryString(string.Empty);
        query["pageNumber"] = request.PageNumber.ToString();
        query["pageSize"] = request.PageSize.ToString();
        if (!string.IsNullOrWhiteSpace(request.Technology)) query["technology"] = request.Technology;
        if (request.Difficulty.HasValue) query["difficulty"] = request.Difficulty.Value.ToString();
        if (!string.IsNullOrWhiteSpace(request.Search)) query["search"] = request.Search;
        if (!string.IsNullOrWhiteSpace(request.SortBy)) query["sortBy"] = request.SortBy;
        if (!string.IsNullOrWhiteSpace(request.SortDir)) query["sortDir"] = request.SortDir;

        var url = "/api/questions?" + query.ToString();
        var resp = await http.GetFromJsonAsync<PagedResult<QuestionDto>>(url, ct);
        return resp ?? new PagedResult<QuestionDto>();
    }

    public Task<QuestionDto?> GetAsync(Guid id, CancellationToken ct) =>
        http.GetFromJsonAsync<QuestionDto>($"/api/questions/{id}", ct);

    public async Task<QuestionDto> CreateAsync(CreateQuestionRequest request, CancellationToken ct)
    {
        var res = await http.PostAsJsonAsync("/api/questions", request, ct);
        res.EnsureSuccessStatusCode();
        var dto = await res.Content.ReadFromJsonAsync<QuestionDto>(cancellationToken: ct);
        return dto!;
    }

    public async Task UpdateAsync(Guid id, UpdateQuestionRequest request, CancellationToken ct)
    {
        var res = await http.PutAsJsonAsync($"/api/questions/{id}", request, ct);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var res = await http.DeleteAsync($"/api/questions/{id}", ct);
        res.EnsureSuccessStatusCode();
    }
}
