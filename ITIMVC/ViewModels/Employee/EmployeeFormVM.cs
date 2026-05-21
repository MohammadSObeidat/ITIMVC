using System.ComponentModel.DataAnnotations;

namespace ITIMVC.ViewModels.Employee
{
    public class EmployeeFormVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(
            10,
            MinimumLength = 2,
            ErrorMessage = "First name must be between 2 and 10 characters."
        )]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(
            10,
            MinimumLength = 2,
            ErrorMessage = "Last name must be between 2 and 10 characters."
        )]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Salary is required.")]
        [Range(
            0,
            double.MaxValue,
            ErrorMessage = "Salary must be greater than or equal to 0."
        )]
        public decimal Salary { get; set; }

        public IFormFile? Profile { get; set; }
        public string? ImageUrl { get; set; }


        [Required(ErrorMessage = "Please select a department.")]
        [Range(
            1,
            int.MaxValue,
            ErrorMessage = "Please select a department."
        )]
        public int DepartmentId { get; set; }

        public List<DepartmentListVM> Departments { get; set; } = new();
    }
}
