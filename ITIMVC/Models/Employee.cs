namespace ITIMVC.Models
{
    public class Employee
    {
        public int Id { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public decimal Salary { get; private set; }
        public string? ImageUrl { get; private set; }
        public int DepartmentId { get; private set; }
        public Department Department { get; private set; }

        private Employee() { }

        public Employee(string firstName, string lastName, decimal salary, string? imageUrl, int departmentId)
        {
            UpdateName(firstName, lastName);
            UpdateSalary(salary);
            UpdateImage(imageUrl);
            UpdateDepartment(departmentId);
        }

        public void UpdateName(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                throw new ArgumentException("First name is required.", nameof(firstName));
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException("Last name is required.", nameof(lastName));
            }

            FirstName = firstName;
            LastName = lastName;
        }

        public void UpdateSalary(decimal salary)
        {
            if (salary < 0)
            {
                throw new ArgumentException("Salary cannot be negative.", nameof(salary));
            }

            Salary = salary;
        }

        public void UpdateImage(string? imageUrl)
        {
            ImageUrl = imageUrl;
        }

        public void UpdateDepartment(int departmentId)
        {
            if (departmentId <= 0)
            {
                throw new ArgumentException("A valid department must be selected.", nameof(departmentId));
            }

            DepartmentId = departmentId;
        }
    }
}
