using App.Application.Command;
using App.Application.Query;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IMediator _mediator;
        public StudentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("get-student-list")]
        public async Task<IActionResult> GetStudentList([FromQuery] GetStudentsQuery value)
        {
            var result = await _mediator.Send(value);
            return Ok(result);
        }


        [HttpGet]
        [Route("Get-Student-by-Id-Name")]
        public async Task<IActionResult> GetStudentByNameAndId([FromQuery] GetStudentByNameAndIdQuery value)
        {
            var result = await _mediator.Send(value);
            return Ok(result);
        }
        
        [HttpPost]
        [Route("insert-student")]
        public async Task<IActionResult> InsertStudent([FromBody] InsertStudentCommand command)
        {
           await _mediator.Send(command);
           return Ok("Student Inserted Successfully");
        }

        [HttpPut]
        [Route("update-student")]
        public async Task<IActionResult> UpdateStudent([FromBody] UpdateStudentCommand command)
        {
            await _mediator.Send(command);
            return Ok("Student Updated Successfully");
        }

        [HttpDelete]
        [Route("delete-student")]
        public async Task<IActionResult> DeleteStudent([FromBody] DeleteStudentCommand command)
        {
            await _mediator.Send(command);
            return Ok("Student Deleted Successfully");
        }

    }
}
