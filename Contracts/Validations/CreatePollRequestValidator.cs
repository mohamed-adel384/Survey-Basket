

using SurveyBasket.Api.Contracts.Requests;

namespace SurveyBasket.Api.Contracts.Validations
{
    public class CreatePollRequestValidator:AbstractValidator<CreatePollRequest>
    {
        public CreatePollRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Please add a {PropertyName}")
                .Length(3, 100)
                .WithMessage("title should be at least {MinLength}  and maximum {MaxLength},you entered [{TotalLength}]");


            RuleFor(x => x.Description)
                .NotEmpty()
                .Length(3, 1000)
                ;

        }
    }
}
