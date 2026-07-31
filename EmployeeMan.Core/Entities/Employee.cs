

namespace EmployeeMan.Core.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty; // Keep for now
        public string City { get; set; } = string.Empty;
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public DateOnly JoiningDate { get; set; }

        // New relationships
        public int DepartmentId { get; set; }                    // Foreign Key
        public Department DepartmentNav { get; set; } = null!;  // Navigation (renamed to avoid conflict)
        public EmployeeProfile? Profile { get; set; }            // One-to-One 
        public ICollection<Project> Projects { get; set; } = new List<Project>(); // Many-to-Many

        [ConcurrencyCheck]
        public DateTime LastUpdated { get; set; }
    }
}
