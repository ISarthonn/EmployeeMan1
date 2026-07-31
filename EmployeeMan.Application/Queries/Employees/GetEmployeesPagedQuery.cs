namespace EmployeeMan.Application.Queries.Employees
{
    public class GetEmployeesPagedQuery : IRequest<List<Employee>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; } 
    }
}
