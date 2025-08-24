using FluentValidation;

namespace Interview.Application.Questions.Validators;

public class UpdateQuestionRequestValidator : AbstractValidator<Interview.Application.Questions.Dto.UpdateQuestionRequest>
{
    public UpdateQuestionRequestValidator()
    {
        RuleFor(x => x.Technology).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Text).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.Answer).NotEmpty().MaximumLength(8000);
        RuleFor(x => x.Difficulty).InclusiveBetween(1, 3);
    }
}
