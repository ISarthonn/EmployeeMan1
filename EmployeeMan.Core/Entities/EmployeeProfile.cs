namespace EmployeeMan.Core.Entities
{
    public class EmployeeProfile
    {
        public int Id { get; set; }
        public string Bio { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }

        public int EmployeeId { get; set; }           // Foreign Key
        public Employee Employee { get; set; } = null!; // Navigation
    }
}