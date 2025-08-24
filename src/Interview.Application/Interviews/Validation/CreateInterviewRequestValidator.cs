using FluentValidation;
using Interview.Application.Interviews.Dto;

namespace Interview.Application.Interviews.Validation;

public class CreateInterviewRequestValidator : AbstractValidator<CreateInterviewRequest>
{
    public CreateInterviewRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CandidateName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.CandidateEmail).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.TechnologiesCsv).NotEmpty().MaximumLength(400);
        RuleFor(x => x.ExperienceYears).InclusiveBetween(0, 50);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(15, 240);
        RuleFor(x => x.StartsUtc).GreaterThan(DateTime.UtcNow.AddMinutes(-5));
    }
}
