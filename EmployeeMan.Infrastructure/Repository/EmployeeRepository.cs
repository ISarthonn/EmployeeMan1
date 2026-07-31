

namespace EmployeeMan.Infrastructure.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Employee> GetAllEmployees()
        {
            return _context.Employees
                           .Include(e => e.DepartmentNav)   // Eager loading navigation
                           .Include(e => e.Profile)         // One-to-One
                           .Include(e => e.Projects)        // Many-to-Many
                           .ToList();
        }


        public void AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();

        }

        public List<Employee> GetEmployees(int pageNumber, int pageSize)
        {
            return _context.Employees
                           .OrderBy(e => e.Id)
                           .Skip((pageNumber - 1) * pageSize)
                           .Take(pageSize)
                           .ToList();
        }
        // New
        public List<Department> GetAllDepartments()
        {
            return _context.Departments.ToList();
        }

        public void AddDepartment(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();
        }

        //public List<EmployeeDto> GetAllEmployeesDto()
        //{
        //    return _context.Employees
        //        .AsNoTracking()
        //        .Select(e => new EmployeeDto
        //        {
        //            Id = e.Id,
        //            Name = e.Name,
        //            City = e.City,
        //            DepartmentName = e.DepartmentNav.Name,
        //            ProfileBio = e.Profile != null ? e.Profile.Bio : null,
        //            ProjectNames = e.Projects.Select(p => p.Name).ToList()

        //        }).ToList();
        //}
        public List<DepartmentDto> GetAllDepartmentsDto()
        {
            return _context.Departments
                .AsNoTracking()
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    EmployeeCount = d.Employees.Count
                }).ToList();
        }

        public void Update(Employee employee)
        {
            employee.LastUpdated = DateTime.UtcNow;
            try
            {
                _context.Employees.Update(employee);
                _context.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new Exception("This employee has already been modified by another user.");
            }

        }

    }
}