namespace EmployeeMan.Core.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Navigation Property - One-to-Many
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}