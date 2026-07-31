namespace EmployeeMan.Application.Commands.Departments
{
    public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand>
    {
        private readonly IEmployeeRepository _repository;

        public CreateDepartmentCommandHandler(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public Task Handle(CreateDepartmentCommand command, CancellationToken cancellation)
        {
            _repository.AddDepartment(new Department
            {
                Name = command.Name
            });
            return Task.CompletedTask;
        }
    }
}
