namespace EmployeeMan.Core.Abstraction.Repository
{
    public interface IEmployeeRepository
    {
        public List<Employee> GetAllEmployees();
        void AddEmployee(Employee employee);
        public List<Employee> GetEmployees(int pageNumber, int pageSize);

        //new methods
        List<Department> GetAllDepartments();
        void AddDepartment(Department department);

        List<DepartmentDto> GetAllDepartmentsDto();

        void Update(Employee employee);
    }
}
