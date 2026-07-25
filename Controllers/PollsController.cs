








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
        public async Task<IActionResult> GetAll()
        {
            var polls = await _pollService.GetAllASync();
            var response = polls.Adapt<IEnumerable<Poll>>();

            return Ok(response);

        }

        [HttpGet("{id}")] // -> /api/polls/1
        public async Task<IActionResult> Get([FromRoute] int id
            )
        {
            var poll = await _pollService.GetAsync(id);

            var response =  poll.Adapt<PollResponse>();
            //return Ok(response);

            return poll is null ? NotFound() : Ok(poll);
        }

        [HttpPost()]
        public async Task<IActionResult> Add([FromBody] PollRequest request, [FromServices] IValidator<PollRequest> validator, CancellationToken cancellationToken)
        {

            var newPoll = await _pollService.AddAsync(request.Adapt<Poll>(), cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = newPoll.Id }, newPoll);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] PollRequest request, CancellationToken cancellationToken = default)
        {
            var isUpdated = await _pollService.UpdateAsync(id, request.Adapt<Poll>(),cancellationToken);
            if (!isUpdated)
                return NotFound();

            return NoContent();
        }

        [HttpPut("{id}/TogglePublish")]
        public async Task<IActionResult> TogglePublish([FromRoute] int id, CancellationToken cancellationToken = default)
        {
            var isUpdated = await _pollService.TogglePublishedStatusAsync(id, cancellationToken);
            if (!isUpdated) return NotFound();

            
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken = default)
        {
            var isDeleted = await _pollService.DeleteAsync(id, cancellationToken);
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
 