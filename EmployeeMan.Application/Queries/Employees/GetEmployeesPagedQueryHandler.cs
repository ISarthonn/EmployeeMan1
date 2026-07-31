namespace EmployeeMan.Application.Queries.Employees
{
    public class GetEmployeesPagedQueryHandler : IRequestHandler<GetEmployeesPagedQuery, List<Employee>>
    {
        private readonly IEmployeeRepository _repository;

        public GetEmployeesPagedQueryHandler(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Employee>> Handle(GetEmployeesPagedQuery query, CancellationToken cancellation)
        {
            var result = _repository.GetEmployees(query.PageNumber, query.PageSize);
            return Task.FromResult(result);
        }
    }
}
