using Application.Commands;
using Application.Queries;
using Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EmployeeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("GetAllEmployees")]
        public async Task<ActionResult<List<EmployeeResponse>>> GetAllEmployees()
        {
            var emps = await _mediator.Send(new GetAllEmpolyeesQuery());
            return Ok(emps);
        }

        [HttpPost]
        [Route("CreateEmployee")]
        public async Task<ActionResult<EmployeeResponse>> CreateEmployee([FromBody] CreateEmployeeCommand command)
        {
            var emp = await _mediator.Send(command);
            return Ok(emp);
        }

        [Route("GetEmployeeById/{id}")]
        public async Task<ActionResult<EmployeeResponse>> GetEmployeeById(int id)
        {
            var emp = await _mediator.Send(new GetEmployeeByIdQuery(id));
            if (emp == null)
                return NotFound("Employee not found.");
            return Ok(emp);
        }

        [HttpDelete]
        [Route("DeleteEmployee/{id}")]
        public async Task<ActionResult<bool>> DeleteEmployee(int id)
        {
            var result = await _mediator.Send(new DeleteEmployeeCommand(id));
            if (!result)
                return NotFound(new { message = "Employee not found." });

            return Ok(new
            {
                message = "Employee deleted successfully."
            });
        }

        [HttpGet("GetPagedEmployee")]
        public async Task<ActionResult<PagingResult<EmployeeResponse>>> GetEmployeesPaged([FromQuery] GetEmployeesPagedQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

    }
}
