





using Microsoft.AspNetCore.Mvc.ModelBinding;
using SurveyBasket.Api.Contracts.Requests;
using SurveyBasket.Api.Contracts.Responses;
using System.Diagnostics.Contracts;

namespace SurveyBasket.Api.Controllers
{


    [Route("api/[controller]")]
    [ApiController]
    public class PollsController : ControllerBase
    {
        //private readonly List<poll> _polls = new List<poll>;
       
        private readonly IPollService _pollService;
        public PollsController(IPollService pollService)
        {
                _pollService = pollService;
        }

        [HttpGet("")]
        //[Route("GetAll")]
        public IActionResult GetAll()
        {
            var polls = _pollService.GetAll();
            var response = polls.Adapt<IEnumerable<poll>>();

            return Ok(response);

        }

        [HttpGet("{id}")] // -> /api/polls/1
        public IActionResult Get([FromRoute]int id)
        {
            var poll = _pollService.GetById(id);
            
            var response = poll.Adapt<PollResponse>();
            return Ok(response);

            //return poll is null ? NotFound(): Ok(poll);
        }

        [HttpPost()]
        public IActionResult Add([FromBody]  CreatePollRequest request, [FromServices] IValidator<CreatePollRequest>validator)
        {
            
            var newPoll = _pollService.Add(request.Adapt<poll>() );
            return CreatedAtAction(nameof(Get),new {id = newPoll.Id }, newPoll);
        }

        [HttpPut("{id}")]
        public IActionResult Update([FromRoute] int id , [FromBody] CreatePollRequest request)
        {
            var isUpdated = _pollService.Update(id, request.Adapt<poll>());
            if (!isUpdated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            var isDeleted = _pollService.Delete(id);
            if (!isDeleted)
                return NotFound();
            return NoContent();
        }

        //[HttpGet("Test")]
        [HttpPost("Test")]
        public IActionResult Test([FromBody] Student request)
        {
            //var students = new Student
            //{
            //    Id = 1,
            //    FirstName = "Mohamed",
            //    MiddleName = "Adel",
            //    LastName = "Azazi",
            //    DateOfBirth = new DateTime(1994,8,7),
            //    Department = new Department
            //    {
            //        Id=1,
            //        Name="it"
            //    }
            //};
            //var response = students.Adapt<StudentResponse>();
            return Ok("successsssss");


        }
    }
}
 