using App.Application.Command;
using App.Application.Query;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerApi : ControllerBase
    {
        private readonly IMediator _mediator;
        public CustomerApi(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route ("get-customer-details")]
        public async Task<IActionResult> GetCustomerDetails([FromQuery] GetCustomerQuery value)
        {
            var obj = await _mediator.Send(value);
            return Ok(obj);
        }

        [HttpPost]
        [Route ("insert-customer")]
        
        public async Task<IActionResult> InsertCustomer([FromBody] InsertCustomerCommand request)
        {
            await _mediator.Send(request);
            return Ok("Customer Inserted Successfully");
        }

        [HttpPut]
        [Route ("update-customer")]
        public async Task<IActionResult> UpdateCustomer([FromBody] CustomerUpdateCommand request)
        {
            await _mediator.Send(request);
            return Ok("Customer Updated Successfully");
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteCustomer([FromBody] DeleteCustomerCommand request)
        {
            await _mediator.Send(request);
            return Ok("Delete Successfully");
        }
    }
}
