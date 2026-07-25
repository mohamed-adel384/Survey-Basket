using SurveyBasket.Api.Entities;

namespace SurveyBasket.Api.Contracts.Validations
{
    public class StudentValidator:AbstractValidator<Student>
    {
        public StudentValidator()
        {
            RuleFor(x => x.DateOfBirth)
                .Must(x => DateTime.Today > x.AddYears(18))
                .WithMessage("{PropertyName} is valid,age should be 18");
        }

       
    }
}
