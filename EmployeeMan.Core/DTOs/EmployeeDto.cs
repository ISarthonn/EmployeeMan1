namespace EmployeeMan.Core.DTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        // Flattened relationships
        public string DepartmentName { get; set; } = string.Empty;
        public string? ProfileBio { get; set; }          // From One-to-One
        public List<string> ProjectNames { get; set; } = new List<string>();

    }
}
