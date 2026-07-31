namespace EmployeeMan.Application.Commands.Departments
{
    public class CreateDepartmentCommand : IRequest
    {
        public string Name { get; set; } = string.Empty;
    }
}
