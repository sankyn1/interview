using AutoMapper;
using FluentValidation;
using Interview.Application.Interviews.Abstractions;
using Interview.Application.Interviews.Dto;
using Interview.Domain.Entities;
using Interview.Infrastructure.Email;
using Interview.Infrastructure.Security;
using Microsoft.Extensions.Configuration;

namespace Interview.Infrastructure.Interviews;

public class InterviewService : IInterviewService
{
    private readonly IInterviewRepository _repo;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateInterviewRequest> _validator;
    private readonly IGuestTokenService _token;
    private readonly IEmailSender _email;
    private readonly IConfiguration _cfg;

    public InterviewService(IInterviewRepository repo,
                            IMapper mapper,
                            IValidator<CreateInterviewRequest> validator,
                            IGuestTokenService token,
                            IEmailSender email,
                            IConfiguration cfg)
    {
        _repo = repo; _mapper = mapper; _validator = validator; _token = token; _email = email; _cfg = cfg;
    }

    public async Task<InterviewSummaryDto> CreateAsync(CreateInterviewRequest req, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(req, ct);

        var entity = new Interview.Domain.Entities.Interview
        {
            Id = Guid.NewGuid(),
            Title = req.Title,
            CandidateName = req.CandidateName,
            CandidateEmail = req.CandidateEmail,
            TechnologiesCsv = req.TechnologiesCsv,
            ExperienceYears = req.ExperienceYears,
            StartsUtc = req.StartsUtc,
            DurationMinutes = req.DurationMinutes,
            Status = InterviewStatus.Scheduled
        };

        if (req.InterviewerUserId.HasValue)
            entity.Participants.Add(new InterviewParticipant { Id = Guid.NewGuid(), InterviewId = entity.Id, UserId = req.InterviewerUserId, Role = InterviewRole.Interviewer });

        await _repo.AddAsync(entity, ct);
        await _repo.SaveChangesAsync(ct);

        return _mapper.Map<InterviewSummaryDto>(entity);
    }

    public Task<Interview.Domain.Entities.Interview?> GetAsync(Guid id, CancellationToken ct) => _repo.GetAsync(id, ct);

    public async Task<IReadOnlyList<InterviewSummaryDto>> ListAsync(CancellationToken ct)
    {
        var list = await _repo.ListAsync(ct);
        return list.Select(_mapper.Map<InterviewSummaryDto>).ToList();
    }

    public async Task<InviteResponseDto> InviteAsync(Guid id, CancellationToken ct)
    {
        var iv = await _repo.GetAsync(id, ct);
        if (iv is null) throw new KeyNotFoundException("Interview not found.");

        var token = _token.CreateToken(iv.Id, iv.CandidateEmail);
        var mvcBase = _cfg["Mvc:BaseUrl"] ?? "https://localhost:7177";
        var url = $"{mvcBase}/Candidate/Join?token={Uri.EscapeDataString(token)}";

        await _email.SendAsync(iv.CandidateEmail, $"Interview invite: {iv.Title}",
            $"Hello {iv.CandidateName},<br/>Your interview is scheduled at {iv.StartsUtc:u}.<br/>Join link: <a href=\"{url}\">{url}</a>", ct);

        return new InviteResponseDto(url);
    }
}
