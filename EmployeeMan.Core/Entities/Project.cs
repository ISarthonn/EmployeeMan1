namespace EmployeeMan.Core.Entities
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Many-to-Many Navigation
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}