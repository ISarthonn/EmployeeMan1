namespace EmployeeMan.Application.Commands.Employees
{
    public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand>
    {
        private readonly IEmployeeRepository _repository;

        public UpdateEmployeeCommandHandler(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public Task Handle(UpdateEmployeeCommand command, CancellationToken cancellation) {

            var employee = new Employee
            {
                Id = command.Id,
                Name = command.Name,
                City = command.City,

            };
            try
            {
                _repository.Update(employee);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
            return Task.CompletedTask;
        }
    }
}
