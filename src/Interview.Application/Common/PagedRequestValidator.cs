using FluentValidation;
using Interview.Application.Common;

namespace Interview.Application.Common;

public class PagedRequestValidator : AbstractValidator<PagedRequest>
{
    public PagedRequestValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).GreaterThan(0).LessThanOrEqualTo(100);
        RuleFor(x => x.Difficulty).InclusiveBetween(1, 3).When(x => x.Difficulty.HasValue);
        RuleFor(x => x.Technology).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Technology));
        RuleFor(x => x.Search).MaximumLength(200).When(x => !string.IsNullOrWhiteSpace(x.Search));
    }
}
