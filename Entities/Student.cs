using SurveyBasket.Api.ValidationAttributes;
using System.ComponentModel;

namespace SurveyBasket.Api.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        //[MinAge(18,ErrorMessage = " Mu error custom Error message")]
        [MinAge(18)]
        [DisplayName("DAte of Birth")]
        public DateTime DateOfBirth { get; set; }
        //public Department Department { get; set; } = default!;
    }

    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;


    }
}
