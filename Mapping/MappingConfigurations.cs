using SurveyBasket.Api.Contracts.Responses;

namespace SurveyBasket.Api.Mapping
{
    public class MappingConfigurations : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<poll, PollResponse>()
                .Map(dest => dest.Notes, src => src.Description);

            //config.NewConfig<Student, StudentResponse>().TwoWays()
            //    .Map(dest => dest.FullName, src => $"{src.FirstName} {src.MiddleName} {src.LastName}")
            //    .Map(dest => dest.Age, src => DateTime.Now.Year - src.DateOfBirth.Year)
            //    .Map(dest => dest.DepartmentName, src => src.Department.Name);
                //.Ignore(dest => dest.DepartmentName);


        }
    }
}
