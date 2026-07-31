namespace EmployeeMan.Application.Queries.Employees
{
    public class GetAllEmployeesDtoQueryHandler : IRequestHandler<GetAllEmployeesDtoQuery, List<EmployeeDto>>
    {
        private readonly IEmployeeRepository _repository;
        private readonly IMapper _mapper;

        public GetAllEmployeesDtoQueryHandler(IEmployeeRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public Task<List<EmployeeDto>> Handle(GetAllEmployeesDtoQuery query, CancellationToken cancellation)
        {
            var employees = _repository.GetAllEmployees();
            var result = _mapper.Map<List<EmployeeDto>>(employees);
            return Task.FromResult(result);
        }
    }
}
