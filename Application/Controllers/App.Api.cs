using App.Application;
using App.Application.Command;
using App.Application.Query;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.AccessControl;


namespace Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class App : ControllerBase
    {
        private readonly IMediator _mediator;
        public App(IMediator mediator)
        {
           _mediator = mediator;
        }
        [HttpGet]
        [Route("get-user")]
        public async Task<IActionResult> GetUserDetails([FromQuery] QueryUser value)
        {
            var response =  await _mediator.Send(value);  
            return Ok(response);
        }

        [HttpPost]
        [Route("Insert-user")]
        public async Task<IActionResult> InsertUser([FromBody] CommandInsertUser value)
        {
            await _mediator.Send(value);
            return Ok("User Inserted Successfully");
        }

        [HttpPost]
        [Route("Insert-User1")]
        public async Task<IActionResult> InsertUser1([FromBody] CommandInsert value)
        {
             await _mediator.Send(value);
            return Ok("User inserted Successfully");
        }

        [HttpGet]
        [Route("get-user-info")]
        public async Task<IActionResult> GetUserInfo([FromQuery] QueryUser1 value)
        {
            var result = await _mediator.Send(value);
            return Ok(result);
        }

        
    }
}
