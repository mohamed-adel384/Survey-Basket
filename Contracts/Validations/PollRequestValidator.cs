

using SurveyBasket.Api.Contracts.Requests;

namespace SurveyBasket.Api.Contracts.Validations
{
    public class PollRequestValidator:AbstractValidator<PollRequest>
    {
        public PollRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Please add a {PropertyName}")
                .Length(3, 100)
                .WithMessage("title should be at least {MinLength}  and maximum {MaxLength},you entered [{TotalLength}]");


            RuleFor(x => x.Summary)
                .NotEmpty()
                .Length(3, 1500);

            RuleFor(x => x.StartAt)
                .NotEmpty()
                .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today));
            RuleFor(x => x.EndAt)
                .NotEmpty();

            RuleFor(x => x)
                .Must(HasValidDates)
                .WithName(nameof(PollRequest.EndAt))
                .WithMessage("{PropertyName} must be greater than or equal start date");

            
        }
        private bool HasValidDates(PollRequest pollRequest)
        {
            return pollRequest.EndAt >= pollRequest.StartAt;
        }
    }
    
}
