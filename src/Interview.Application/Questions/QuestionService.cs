using AutoMapper;
using AutoMapper.QueryableExtensions;
using Interview.Application.Common;
using Interview.Application.Questions.Abstractions;
using Interview.Application.Questions.Dto;
using Interview.Domain.Entities;

namespace Interview.Application.Questions;

public class QuestionService : IQuestionService
{
    private readonly IQuestionRepository _repo;
    private readonly IMapper _mapper;

    public QuestionService(IQuestionRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<QuestionDto?> GetAsync(Guid id, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        return entity is null ? null : _mapper.Map<QuestionDto>(entity);
    }

    public async Task<PagedResult<QuestionDto>> SearchAsync(PagedRequest request, CancellationToken ct)
    {
        var (items, total) = await _repo.SearchAsync(request,  ct);

        var dtos = items.Select(q => _mapper.Map<QuestionDto>(q)).ToList();
        return new PagedResult<QuestionDto>
        {
            Items = dtos,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = total
        };
    }

    public async Task<QuestionDto> CreateAsync(CreateQuestionRequest request, CancellationToken ct)
    {
        var entity = _mapper.Map<Question>(request);
        await _repo.AddAsync(entity, ct);
        return _mapper.Map<QuestionDto>(entity);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateQuestionRequest request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        if (entity is null) return false;

        _mapper.Map(request, entity);
        await _repo.UpdateAsync(entity, ct);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        if (entity is null) return false;

        await _repo.DeleteAsync(entity, ct);
        return true;
    }
}
