namespace EmployeeMan.Application.Commands.Employees
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand>
    {
        private readonly IEmployeeRepository _repository;

        public CreateEmployeeCommandHandler(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public Task Handle(CreateEmployeeCommand command, CancellationToken cancellation)
        {
            var employee = new Employee
            {
                Name = command.Name,
                City = command.City,
                DepartmentId = command.DepartmentId,
            };

            _repository.AddEmployee(employee);
            return Task.CompletedTask;
        }
    }
}
