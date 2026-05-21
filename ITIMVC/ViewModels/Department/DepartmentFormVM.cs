using System.ComponentModel.DataAnnotations;

namespace ITIMVC.ViewModels.Department
{
    public class DepartmentFormVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [MaxLength(20, ErrorMessage = "Please enter a name between 2 and 20 characters.")]
        [MinLength(2, ErrorMessage = "Please enter a name between 2 and 20 characters.")]
        public string Name { get; set; }
    }
}
