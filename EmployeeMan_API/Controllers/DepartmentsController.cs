
using EmployeeMan.Application.Commands.Departments;
using EmployeeMan.Application.Queries.Departments;

namespace EmployeeMan_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DepartmentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DepartmentsController(IMediator mediator)
        {
            _mediator = mediator;
        }
    }
}