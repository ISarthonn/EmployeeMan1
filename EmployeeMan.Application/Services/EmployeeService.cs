//namespace EmployeeMan.Application.Services
//{
//    public class EmployeeService : IEmployeeService
//    {
//        private readonly IEmployeeRepository repository;
//        private readonly IMapper _mapper;

//        public EmployeeService(IEmployeeRepository repository, IMapper mapper)
//        {
//            this.repository = repository;
//            _mapper = mapper;
//        }

//        public List<EmployeeDto> GetAllEmployeesDto()
//        {
//            var employees = repository.GetAllEmployees();
//            return _mapper.Map<List<EmployeeDto>>(employees);
//        }
//        public void AddEmployee(Employee employee)
//        {
//            // Auto - increment removed - let DB handle it(Identity)
//            repository.AddEmployee(employee);
//        }

//        public List<Employee> GetEmployees(int pageNumber, int pageSize)
//        {
//            return repository.GetEmployees(pageNumber, pageSize);
//        }

//        //new
//        public List<Department> GetAllDepartments()
//        {
//            return repository.GetAllDepartments();
//        }

//        public void AddDepartment(Department department)
//        {
//            repository.AddDepartment(department);
//        }

//        public List<DepartmentDto> GetAllDepartmentsDto()
//        {
//            return repository.GetAllDepartmentsDto();
//        }

//        public void UpdateEmployee(Employee employee)
//        {
//            try
//            {
//                repository.Update(employee);
//            }
//            catch (DbUpdateConcurrencyException)
//            {
//                throw;
//            }
//        }
//    }
//}
