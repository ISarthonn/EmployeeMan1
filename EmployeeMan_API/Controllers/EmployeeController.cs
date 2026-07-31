namespace EmployeeMan_API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[Controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EmployeeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        //[HttpGet]
        //[Authorize(Policy = "ITHROnly")]
        ////[AllowAnonymous]
        //public IActionResult GetAllEmployeesdto()
        //{
        //    return Ok(service.GetAllEmployeesDto());
        //}

        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeCommand command)
        {
            await _mediator.Send(command);
            return Ok("Employee Added Successfully");
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployeesDto()
        {
            var result = await _mediator.Send(new GetAllEmployeesDtoQuery());
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateEmployeeCommand command)
        {
            command.Id = id;
            try
            {
                await _mediator.Send(command);
                return Ok();
            }
            catch(DbUpdateConcurrencyException)
            {
                return Conflict(new { Message = "Employee was modified by another user." });
            }
        }

        //[HttpPost]
        //[Authorize(Roles = "Admin")]
        //public IActionResult AddEmployee(Employee employee)
        //{
        //    service.AddEmployee(employee);

        //    return Ok("Employee Added Successfully");
        //}

        //[HttpGet("pagination")]
        //public IActionResult GetEmployees([FromQuery] int pageNumber, [FromQuery] int pageSize)
        //{
        //    var employees = service.GetEmployees(pageNumber, pageSize);

        //    return Ok(employees);
        //}


        //[HttpGet("with-details")]
        //public IActionResult GetWithDetails()
        //{
        //    var employees = service.GetAllEmployees();
        //    return Ok(employees);
        //}

        //[HttpGet("dto")]
        //public IActionResult GetAllEmployeesDto()
        //{
        //    var employees = service.GetAllEmployeesDto();
        //    return Ok(employees);
        //}

        //[HttpGet("departments/dto")]
        //public IActionResult GetAllDepartmentsDto()
        //{
        //    var departments = service.GetAllDepartmentsDto();
        //    return Ok(departments);
        //}

        //[HttpPut("{id}")]
        
        //public IActionResult Update(int id, EmployeeDto dto)
        //{
        //    try
        //    {
        //        Employee employee = new Employee
        //        {
        //            Id = id,
        //            Name = dto.Name,
        //            City = dto.City,
        //        };

        //        service.UpdateEmployee(employee);

        //        return Ok();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        return Conflict(new
        //        {
        //            Message = "Employee was modified by another user."
        //        });
        //    }
        //}
    }
}
