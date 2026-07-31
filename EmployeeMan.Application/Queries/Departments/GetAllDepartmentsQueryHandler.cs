namespace EmployeeMan.Application.Queries.Departments
{
    public class GetAllDepartmentsQueryHandler : IRequestHandler<GetAllDepartmentsQuery, List<Department>>
    {
        private readonly IEmployeeRepository _repository;

        public GetAllDepartmentsQueryHandler(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Department>> Handle(GetAllDepartmentsQuery query, CancellationToken cancellation)
        {
            var department = _repository.GetAllDepartments();
            return Task.FromResult(department);
        }
    }
}
