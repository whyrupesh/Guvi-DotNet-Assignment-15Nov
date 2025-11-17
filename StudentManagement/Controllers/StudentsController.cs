using Microsoft.AspNetCore.Mvc;
using StudentManagement.CQRS.Interfaces;
using StudentManagement.CQRS.Commands;
using StudentManagement.CQRS.Queries;
using StudentManagement.Dtos;

namespace StudentManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public StudentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IEnumerable<StudentDto>> Get()
        {
            var query = new GetAllStudentsQuery();
            return await _mediator.Send(query);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AddStudentCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.Name)) return BadRequest("Name is required");
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(Get), new { id }, new { id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] UpdateStudentCommand command)
        {
            if (id != command.Id) return BadRequest("Id mismatch");
            var ok = await _mediator.Send(command);
            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cmd = new DeleteStudentCommand { Id = id };
            var ok = await _mediator.Send(cmd);
            return ok ? NoContent() : NotFound();
        }
    }
}
