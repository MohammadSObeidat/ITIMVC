namespace ITIMVC.Models
{
    // Represents a department entity with encapsulated business rules.
    public class Department
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public List<Employee>? Employees { get; private set; }

        // Required by EF Core
        private Department() { }

        // Creates a new department with a validated name.
        public Department(string name)
        {
            UpdateName(name);
        }

        // Updates the department name with validation.
        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Department name is required.", nameof(name));
            }

            Name = name;
        }
    }
}
