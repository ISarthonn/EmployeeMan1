namespace EmployeeMan.Application.Commands.Employees
{
    public class CreateEmployeeCommand : IRequest
    {
        public string Name {  get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
    }
}
