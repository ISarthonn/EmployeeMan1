namespace EmployeeMan.Application.Commands.Employees
{
    public class UpdateEmployeeCommand : IRequest
    {
        public int Id {  get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
    }
}
