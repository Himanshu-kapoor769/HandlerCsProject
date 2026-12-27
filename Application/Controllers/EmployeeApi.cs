using App.Application.Command;
using App.Application.Query;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeApi : ControllerBase
    {
        private readonly IMediator _mediator;
        public EmployeeApi(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route ("get-employee-details")]
        public async Task<IActionResult> GetEmployeeDetails([FromQuery]  GetEmployeeQuery response)
        {
            var list = await _mediator.Send(response);
            return Ok(list);
        }

        [HttpPost]
        [Route ("insert-employee")]
        public async Task<IActionResult> InsertEmployee([FromBody] EmployeeInsertCommand request)
        {
            await _mediator.Send(request);
            return Ok("Employee Inserted Successfully");
        }

        [HttpPut]
        [Route ("update-employee")]
        public async Task<IActionResult> UpdateEmployee([FromBody] EmployeeUpdateCommand request)
        {
            await _mediator.Send(request);
            return Ok("Update Successfully");
        }
    }
}
